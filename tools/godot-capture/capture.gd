extends Node
# The capture scene of tools/godot-capture/capture.mjs, which copies this file
# into _capture/ of a throwaway project copy. It loads the real bay, plays a
# list of shots and saves the frame of each one as a PNG, then quits. It must
# run in a window, because a headless run renders nothing, so it moves that
# window outside every screen, where it covers nobody's work. Godot puts a
# window that starts out there back on a screen, so the move happens here.
#
#   godot --path <copy> res://_capture/capture.tscn -- --shots=<json> --out=<dir>
#
# A shot is { "name", "eye", "target", "ship_frame", "shuttle", "beside_wreck",
# "wreck", "rock", "press", "hold", "press_held", "wait" }.
# "eye" and "target" place the player and aim the camera, in world
# coordinates, or in the ship's frame when "ship_frame" is true. "press" taps
# input actions in order, "hold" keeps actions down while the frame is taken,
# "press_held" taps actions in order once the holds are down, and "wait" is the
# number of physics frames before the capture (20 when left out). "press" taps
# before the holds go down, so a shot that holds use_tool on the grapple and then
# taps throw_piece, which the grapple reads as an input event, lists the throw in
# "press_held". The holds go up when the shot ends. The player spawns at (0,0,35)
# and the ship sits at (0,-6,-10).
# A shot written to show one solid thing also names it in "shows", which is
# optional: the name of its node in the bay, such as "electronics_bin_sign" or
# "Ship", or a part's id, such as "reactor4-pump-2". When the frame is saved,
# the line through its middle must reach that thing first, passing only through
# see-through things (sight.gd). Otherwise the run prints one line,
# "CAPTURE miss <shot>: should show <thing> but reaches <node>", or "but reaches
# nothing", or "but the bay holds nothing of that name". It still saves every
# frame and its exit code does not change. Name nothing on a shot of open space,
# the emptied berth, an overview or an effect alone.
# A shot with "stencil" resolves a real in-world label after the dock, at
# "stencil_distance" metres, instead of using a fixed eye and target.
# The shuttle is parked within boarding reach of the spawn: "board_shuttle"
# boards it, "launch_shuttle" lifts it off its pad under the thrusters, so
# "hold" flies it, "long_range_scan" opens the long-range panel and
# "close_pass" flies in to the wreck ahead from within 200 m and opens the
# close-pass panel, which takes about 150 frames. The flight out to the ring
# takes a minute, so "shuttle" sets the launched shuttle down at a point in
# the ring's frame, facing the wreck at the ring's origin.
# The tractor beam works from the launched shuttle's seat. "tow_lock" locks it
# on the wreck ahead within 400 m, which draws the beam and opens the tow
# readout (heat gauge, spin, value, crushed parts), "tow_pulse" fires one
# pulsed shot that takes 0.4 rad/s off the wreck's spin, and "tow_release"
# lets go. Press them in a shot's "press" list, and hold "thrust_back" to tow
# the wreck away. The lock, the heat and the wreck's state carry over into the
# next shot, and a shot's "shuttle" key resets the shuttle's fuel count. Two
# "beside_wreck" is a vector in the ring's frame, and sets the launched shuttle
# down that far from the wreck's middle, wherever the wreck has drifted to,
# facing the wreck. It is a close look at what a collision did.
# Two keys set the scene for the beam:
# "wreck" is { "at", "spin", "velocity" }, each a point or vector in the ring's
# frame, which sets the first ring wreck's middle, its spin in rad/s and its
# velocity in m/s. A key left out keeps the wreck's own, and the ring wreck
# starts at the ring's origin tumbling at the spin of Data/ring.json.
# "rock" is { "at", "radius" }, which puts a boulder of that radius in metres
# at a point in the ring's frame. The wreck hits it when the beam tows the
# wreck that way, which crushes parts and lowers the value on the readout.
# "press" also takes dev_dock_worn_hauler in a debug build, which docks the
# hand-built hauler of Data/hauler.json, the ship with the wall panel
# panel-port-1a, in the jaws with its console bolted at 90% condition.
# "press" also takes dev_hold_use_tool and dev_release_use_tool in a debug build,
# which put use_tool down and up without a shot's "hold", so the use_tool of the
# driver or the grapple stays down from one shot to the next and a later shot can
# tap reel_in or throw_piece. The render check runs the default branch's copy of
# this script and refuses a shot key it does not read, so a shots file made for
# it uses these two inputs and not "press_held".
# "press" also takes dev_tired_mild, dev_tired_heavy and dev_tired_severe in a
# debug build, which start the next tiredness wave announcement at that level;
# the wave itself starts 300 frames later.
# "press" also takes dev_shadow_starts, dev_fuel_cells_run_out and
# dev_sun_returns in a debug build, which move the day to the shadow pass, and
# dev_bank_on_bench, which cuts the wreck's battery bank free onto the workshop
# bench.
# "press" also takes the inputs of Game/Bay/WellbeingDevKeys.cs in a debug build:
# dev_food_gone, dev_water_gone, dev_stores_gone and dev_stores_back set the
# stores, dev_morale_minus_5, dev_morale_0, dev_morale_5 and dev_morale_20 set
# morale, dev_player_rested makes the player freshly slept, and dev_awake_<N>
# (720, 900, 1200, 1500, 1900, 2300, 2400) keeps them awake for N seconds at the
# pace the stores and morale give, and starts the next wave's announcement when
# they are then tired. Press dev_awake_<N> last in a shot's list.

const Sight := preload("sight.gd")
const OFF_SCREEN := Vector2i(-20000, -20000)

var shots := []
var out_dir := "user://capture"


func _ready() -> void:
	if not OS.get_user_data_dir().replace("\\", "/").get_file().begins_with("Write-off-Capture-"):
		push_error("Capture-only user data directory not active")
		get_tree().quit(2)
		return
	get_window().position = OFF_SCREEN
	for a in OS.get_cmdline_user_args():
		if a.begins_with("--shots="):
			var f := FileAccess.open(a.substr(8), FileAccess.READ)
			shots = JSON.parse_string(f.get_as_text())
		elif a.begins_with("--out="):
			out_dir = a.substr(6)
	DirAccess.make_dir_recursive_absolute(out_dir)
	var bay = load("res://Game/Bay/Bay.tscn").instantiate()
	add_child(bay)
	_run.call_deferred(bay)


func _v(a) -> Vector3:
	return Vector3(a[0], a[1], a[2])


func _place(bay, s) -> void:
	var player = bay.get_node("EvaPlayer")
	var eye := _v(s.eye)
	var target := _v(s.target)
	if s.get("ship_frame", false):
		var ship = bay.get_node("Ship")
		eye = ship.to_global(eye)
		target = ship.to_global(target)
	player.global_position = eye
	player.velocity = Vector3.ZERO
	player.look_at(target)


# Resolve the real visible stencil after docking; seeds can put the refit in a different room.
func _place_at_stencil(bay, shot) -> bool:
	var player: CharacterBody3D = bay.get_node("EvaPlayer")
	var ship: Node3D = bay.get_node("Ship")
	for node in ship.find_children("*", "Label3D", true, false):
		var sign := node as Label3D
		if sign.text != shot.stencil or not sign.is_visible_in_tree():
			continue
		if _frame_stencil(player, sign, float(shot.get("stencil_distance", 3.0))):
			return true
	push_error("CAPTURE missing unobstructed stencil: " + str(shot.stencil))
	return false


func _frame_stencil(player: CharacterBody3D, sign: Label3D, distance: float) -> bool:
	var anchor := sign.global_position
	var side := sign.global_basis.x.normalized()
	var forward := sign.global_basis.z.normalized()
	var space := sign.get_world_3d().direct_space_state
	for offset in [0.0, -0.75, 0.75]:
		var aim := anchor + forward * 0.06
		var eye := aim + forward * distance + side * float(offset) - Vector3.UP * 0.85
		var ray := PhysicsRayQueryParameters3D.create(eye, aim, 0xFFFFFFFF, [player.get_rid()])
		ray.hit_from_inside = true
		if not space.intersect_ray(ray).is_empty():
			continue
		player.global_position = eye
		player.velocity = Vector3.ZERO
		player.look_at(anchor - Vector3.UP * 0.48 - forward * 0.35)
		print("CAPTURE stencil ", sign.text, " on ", sign.get_parent().name, " at ", anchor)
		return true
	return false


func _set_down(bay, s) -> void:
	var ring = bay.get_node("Ring")
	var at: Vector3 = ring.to_global(_v(s.shuttle))
	# The last argument is ShuttleState.Flying.
	bay.get_node("Shuttle").Place(at, ring.global_position, 2)


func _wreck_body(bay) -> RigidBody3D:
	for body in bay.get_node("Ring").get_children():
		if body is RigidBody3D:
			return body
	return null


func _set_beside_wreck(bay, offset) -> void:
	var body := _wreck_body(bay)
	var middle: Vector3 = body.to_global(body.center_of_mass)
	# The last argument is ShuttleState.Flying.
	bay.get_node("Shuttle").Place(middle + _v(offset), middle, 2)


func _set_wreck(bay, w) -> void:
	var ring = bay.get_node("Ring")
	var body := _wreck_body(bay)
	if w.has("at"):
		var at: Vector3 = ring.to_global(_v(w.at))
		body.global_position = at - body.global_basis * body.center_of_mass
	if w.has("spin"):
		body.angular_velocity = _v(w.spin)
	if w.has("velocity"):
		body.linear_velocity = _v(w.velocity)


func _add_rock(bay, r) -> void:
	var ring = bay.get_node("Ring")
	var rock := StaticBody3D.new()
	rock.name = "Rock"
	# The ring's grains sit on physics layer 4, which only a wreck in tow hits.
	rock.collision_layer = 4
	rock.collision_mask = 0
	var shape := CollisionShape3D.new()
	shape.shape = SphereShape3D.new()
	shape.shape.radius = r.radius
	rock.add_child(shape)
	var look := MeshInstance3D.new()
	look.mesh = ring.Rock
	look.scale = Vector3.ONE * (2.0 * r.radius)
	rock.add_child(look)
	ring.add_child(rock)
	rock.position = _v(r.at)


func _press(actions) -> void:
	# The game reads toggles from input events, which Input.action_press does not send.
	for action in actions:
		for pressed in [true, false]:
			var ev := InputEventAction.new()
			ev.action = action
			ev.pressed = pressed
			Input.parse_input_event(ev)
			await _frames(3)


func _run(bay) -> void:
	await _frames(30)
	var bay_name: String = bay.name
	var i := 0
	for s in shots:
		var bay_id: int = bay.get_instance_id()
		if s.has("eye"):
			_place(bay, s)
		if s.has("shuttle"):
			_set_down(bay, s)
		if s.has("beside_wreck"):
			_set_beside_wreck(bay, s.beside_wreck)
		if s.has("wreck"):
			_set_wreck(bay, s.wreck)
		if s.has("rock"):
			_add_rock(bay, s.rock)
		await _press(s.get("press", []))
		for action in s.get("hold", []):
			Input.action_press(action)
		await _press(s.get("press_held", []))
		await _frames(int(s.get("wait", 20)))
		bay = get_node(bay_name)
		if bay.get_instance_id() != bay_id and s.has("eye"):
			_place(bay, s)
		if s.has("stencil"):
			if not _place_at_stencil(bay, s):
				get_tree().quit(2)
				return
			await RenderingServer.frame_post_draw
		var img := get_viewport().get_texture().get_image()
		var path: String = out_dir.path_join("%02d-%s.png" % [i, s.get("name", "shot")])
		img.save_png(path)
		print("CAPTURE saved ", path)
		Sight.check(bay, str(s.get("name", "shot")), str(s.get("shows", "")))
		for action in s.get("hold", []):
			Input.action_release(action)
		i += 1
	get_tree().quit()


func _frames(n: int) -> void:
	for k in n:
		await get_tree().physics_frame
