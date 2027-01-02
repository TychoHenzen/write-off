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
# A shot is { "name", "eye", "target", "ship_frame", "shuttle", "shuttle_target", "beside_wreck",
# "wreck", "rock", "tow_crush", "setup", "impact", "aim_impact", "capture_eye", "press", "hold",
# "press_held", "finish_press", "wait", "wait_for_ring", "expect_scan",
# "expect_tow", "expect_tow_released", "flight_waypoints",
# "minimum_pad_distance", "maximum_ring_distance" }.
# "setup" taps inputs before the shot's position and impact are set. "eye"
# and "target" place the player and aim the camera, in world
# coordinates, or in the ship's frame when "ship_frame" is true. "press" taps
# input actions in order, "hold" keeps actions down while the frame is taken,
# "press_held" taps actions in order once the holds are down, and "wait" is the
# number of physics frames before the capture (20 when left out). "press" taps
# before the holds go down, so a shot that holds use_tool on the grapple and then
# taps throw_piece, which the grapple reads as an input event, lists the throw in
# "press_held". "finish_press" taps after waiting, and "wait_for_ring" waits
# for the registry before profiling. The holds go up when the shot ends. The
# player spawns at (0,0,35)
# and the ship sits at (0,-6,-10).
# "impact" sets a loose ship piece's mass, starting distance, speed and optional
# scale before normal physics carries it into the stationary player.
# A shot written to show one solid thing also names it in "shows", which is
# optional: the name of its node in the bay, such as "electronics_bin_sign" or
# "Ship", or a part's id, such as "reactor4-pump-2". When the frame is saved,
# the line through its middle must reach that thing first, passing only through
# see-through things (sight.gd). Otherwise the run prints one line,
# "CAPTURE miss <shot>: should show <thing> but reaches <node>", or "but reaches
# nothing", or "but the bay holds nothing of that name". It still saves every
# frame and its exit code does not change. Name nothing on a shot of open space,
# the emptied berth, an overview or an effect alone.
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
# "press" also takes dev_health_full, dev_health_workshop, dev_health_rescue,
# dev_health_save, dev_health_fresh_wreck and dev_health_strip_skin for the
# health examples' starting conditions. dev_water_four is one of
# WellbeingDevKeys.cs.

const Sight := preload("sight.gd")
const OFF_SCREEN := Vector2i(-20000, -20000)

var shots := []
var out_dir := "user://capture"
var profile_name := ""
var profile_frames := []
var profile_tick := 0
var profile_physics_frame := 0
var launch_physics_frame := -1
var ring_ready_reported := false
var ring_ready_ticks := -1
var initial_bay_name := ""
var measured_viewports := []
var pad_position := Vector3.ZERO


func _ready() -> void:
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
	bay.get_node("SaveDesk").Folder = out_dir.path_join("saves")
	pad_position = bay.get_node("Shuttle").global_position
	var story = JSON.parse_string(FileAccess.get_file_as_string("res://Data/story.json"))
	print(
		"CAPTURE workload: seed=", story.world_seed,
		" resolution=", get_window().size,
		" physics-hz=", Engine.physics_ticks_per_second,
		" renderer=", RenderingServer.get_current_rendering_method()
	)
	_measure_viewports()
	_run.call_deferred(bay)


func _measure_viewports() -> void:
	measured_viewports = [get_viewport()]
	for viewport in find_children("*", "SubViewport", true, false):
		if viewport.render_target_update_mode != SubViewport.UPDATE_DISABLED:
			measured_viewports.append(viewport)
	for viewport in measured_viewports:
		RenderingServer.viewport_set_measure_render_time(viewport.get_viewport_rid(), true)
	print(
		"CAPTURE gpu probe: renderer=", RenderingServer.get_current_rendering_method(),
		" active-viewports=", measured_viewports.size()
	)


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


func _set_down(bay, s) -> void:
	var ring = bay.get_node("Ring")
	var at: Vector3 = ring.to_global(_v(s.shuttle))
	var target: Vector3 = ring.global_position
	if s.has("shuttle_target"):
		target = ring.to_global(_v(s.shuttle_target))
	# The last argument is ShuttleState.Flying.
	bay.get_node("Shuttle").Place(at, target, 2)


# Both the baseline and the candidate register actual WreckBody rigid children
# directly on Ring; debris is static. The C# registry API differs by revision.
func _wreck_bodies(ring: Node3D) -> Array[RigidBody3D]:
	var bodies: Array[RigidBody3D] = []
	for body in ring.get_children():
		if body is RigidBody3D:
			bodies.append(body)
	return bodies


func _wreck_body(bay) -> RigidBody3D:
	var bodies := _wreck_bodies(bay.get_node("Ring"))
	return null if bodies.is_empty() else bodies[0]


func _nearest_wreck(at: Vector3, bodies: Array[RigidBody3D]) -> RigidBody3D:
	var nearest: RigidBody3D = null
	var distance := INF
	for body in bodies:
		var middle := body.to_global(body.center_of_mass)
		var candidate := at.distance_to(middle)
		if candidate < distance:
			nearest = body
			distance = candidate
	return nearest


func _nearest_wreck_distance(at: Vector3, bodies: Array[RigidBody3D]) -> float:
	var body := _nearest_wreck(at, bodies)
	return INF if body == null else at.distance_to(body.to_global(body.center_of_mass))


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
	var rock_shape := CollisionShape3D.new()
	rock_shape.shape = SphereShape3D.new()
	rock_shape.shape.radius = r.radius
	rock.add_child(rock_shape)
	var look := MeshInstance3D.new()
	look.mesh = ring.Rock
	look.scale = Vector3.ONE * (2.0 * r.radius)
	rock.add_child(look)
	ring.add_child(rock)
	rock.position = _v(r.at)


func _tow_rock_front(wreck: RigidBody3D, direction: Vector3) -> Dictionary:
	var front := Vector3.ZERO
	var furthest := -INF
	for hull_shape in wreck.get_children():
		if not hull_shape is CollisionShape3D or not hull_shape.shape is ConvexPolygonShape3D:
			continue
		for hull_point in hull_shape.shape.points:
			var world_point: Vector3 = hull_shape.to_global(hull_point)
			var distance := world_point.dot(direction)
			if distance > furthest:
				furthest = distance
				front = world_point
	return {"point": front, "found": furthest > -INF}


func _add_tow_crush_rock(bay, shuttle: Node3D, wreck: RigidBody3D, test) -> Dictionary:
	var radius := float(test.radius)
	var direction := (shuttle.global_position - wreck.global_position).normalized()
	if direction.is_zero_approx():
		push_error("CAPTURE tow crush miss: locked wreck has no approach direction")
		return {}
	var hull_front := _tow_rock_front(wreck, direction)
	if not hull_front.found:
		push_error("CAPTURE tow crush miss: locked wreck has no transformed convex hull")
		return {}
	var front: Vector3 = hull_front.point
	var rock_at: Vector3 = front + direction * (radius + float(test.approach_gap))
	var rock := StaticBody3D.new()
	rock.name = "TowCrushRock"
	rock.collision_layer = 4
	rock.collision_mask = 0
	var rock_shape := CollisionShape3D.new()
	rock_shape.shape = SphereShape3D.new()
	rock_shape.shape.radius = radius
	rock.add_child(rock_shape)
	bay.get_node("Ring").add_child(rock)
	rock.global_position = rock_at
	var clearance := rock.global_position.distance_to(front) - radius
	var contact := {"rock": false}
	wreck.body_entered.connect(func(body): contact.rock = contact.rock or body == rock)
	print("CAPTURE tow-crush placed: wreck=", wreck.name, " rock=", rock.name,
		" hull-front=", front, " rock-position=", rock.global_position,
		" wreck-position=", wreck.global_position, " clearance-m=", clearance)
	return {"rock": rock, "contact": contact, "wreck": wreck}


func _tow_crush_reading(text: String, prefix: String) -> Dictionary:
	var crushed_match := RegEx.new()
	crushed_match.compile("Crushed ([0-9]+) of")
	var value_match := RegEx.new()
	value_match.compile("Value ([0-9,]+) cr")
	var crushed := crushed_match.search(text)
	var value := value_match.search(text)
	if crushed == null or value == null:
		push_error("CAPTURE tow crush miss: could not read displayed damage lines: " + text)
		return {}
	return {
		"crushed": int(crushed.get_string(1)),
		"value": int(value.get_string(1).replace(",", "")),
		"text": text,
		"prefix": prefix,
	}


func _impact_piece(bay, impact) -> RigidBody3D:
	var ship = bay.get_node("Ship")
	var piece = null
	var part_key = impact.get("part", "")
	for body in ship.find_children("*", "RigidBody3D", true, false):
		if body.name == "Piece" and (
			part_key == null or part_key == "" or (part_key is String and body.has_node(part_key))
		):
			piece = body
			break
	if piece == null:
		push_error("CAPTURE impact miss: no loose piece for part %s" % [part_key])
		return null
	var player = bay.get_node("EvaPlayer")
	var direction: Vector3 = player.global_basis.z.normalized()
	piece.mass = impact.mass
	piece.scale = Vector3.ONE * float(impact.get("scale", 1.0))
	var center: Vector3 = player.global_position - direction * float(impact.distance)
	piece.global_position = center - piece.global_basis * piece.center_of_mass
	piece.gravity_scale = 0
	piece.angular_velocity = Vector3.ZERO
	piece.linear_velocity = direction * float(impact.speed)
	piece.sleeping = false
	return piece


func _impact_target(piece: RigidBody3D, part_key) -> MeshInstance3D:
	if not part_key is String or part_key.is_empty():
		push_error("CAPTURE impact aim miss: expected a part key, got %s" % [part_key])
		return null
	var target = piece.find_child(part_key + "-mesh", true, false)
	if not target is MeshInstance3D or target.mesh == null:
		push_error("CAPTURE impact aim miss: no mesh for part %s" % part_key)
		return null
	return target


func _press(actions, wait_delivery := false) -> void:
	# The game reads toggles from input events, which Input.action_press does not send.
	for action in actions:
		for pressed in [true, false]:
			var ev := InputEventAction.new()
			ev.action = action
			ev.pressed = pressed
			var started := Time.get_ticks_usec()
			Input.parse_input_event(ev)
			# A slow frame can contain eight physics ticks. Save/load input must reach
			# a real rendered process frame before the next event or file check.
			if wait_delivery:
				Input.flush_buffered_events()
				await get_tree().process_frame
			await _frames(3)
			var elapsed := (Time.get_ticks_usec() - started) / 1000.0
			if elapsed > 100.0:
				print("CAPTURE input ", action, ": ", elapsed, " ms")


func _process(_delta: float) -> void:
	if launch_physics_frame >= 0 and not ring_ready_reported:
		var initial_bay = get_node_or_null(initial_bay_name)
		if initial_bay != null and initial_bay.get_node("Ring").IsBuilt:
			ring_ready_reported = true
			ring_ready_ticks = Engine.get_physics_frames() - launch_physics_frame
			print("CAPTURE route ring-ready: launch-physics-ticks=", ring_ready_ticks)
	if profile_name.is_empty():
		return
	var now := Time.get_ticks_usec()
	profile_frames.append({
		"frame": (now - profile_tick) / 1000.0,
		"physics-frames": Engine.get_physics_frames() - profile_physics_frame,
		"cpu": Performance.get_monitor(Performance.TIME_PROCESS) * 1000.0,
		"physics": Performance.get_monitor(Performance.TIME_PHYSICS_PROCESS) * 1000.0,
		"memory": OS.get_static_memory_usage() / 1048576.0,
		"gpu": _gpu_time(),
		"render-cpu": _render_cpu_time(),
		"objects": Performance.get_monitor(Performance.OBJECT_COUNT),
		"active-physics": Performance.get_monitor(
			Performance.PHYSICS_3D_ACTIVE_OBJECTS
		),
		"collision-pairs": Performance.get_monitor(
			Performance.PHYSICS_3D_COLLISION_PAIRS
		),
		"islands": Performance.get_monitor(Performance.PHYSICS_3D_ISLAND_COUNT),
		"draw-calls": Performance.get_monitor(
			Performance.RENDER_TOTAL_DRAW_CALLS_IN_FRAME
		),
	})
	profile_tick = now
	profile_physics_frame = Engine.get_physics_frames()


func _gpu_time() -> float:
	var total := 0.0
	for viewport in measured_viewports:
		if not is_instance_valid(viewport) or not viewport.is_inside_tree():
			return -1.0
		var milliseconds: float = RenderingServer.viewport_get_measured_render_time_gpu(
			viewport.get_viewport_rid()
		)
		if milliseconds < 0.0 or is_nan(milliseconds) or is_inf(milliseconds):
			return -1.0
		total += milliseconds
	return total


func _render_cpu_time() -> float:
	var milliseconds := RenderingServer.get_frame_setup_time_cpu()
	for viewport in measured_viewports:
		if is_instance_valid(viewport) and viewport.is_inside_tree():
			milliseconds += RenderingServer.viewport_get_measured_render_time_cpu(viewport.get_viewport_rid())
	return milliseconds


func _percentile(samples: Array, metric: String, share: float) -> float:
	var values := []
	for sample in samples:
		values.append(sample[metric])
	values.sort()
	return values[ceili(share * values.size()) - 1]


func _report_profile(name: String) -> void:
	if profile_frames.is_empty():
		return
	print(
		"CAPTURE profile ", name,
		": frames=", profile_frames.size(),
		" physics-frame-deltas=", profile_frames.reduce(
			func(total, sample): return total + sample["physics-frames"],
			0
		),
		" physics-delta-p95=", _percentile(profile_frames, "physics-frames", 0.95),
		" physics-delta-p99=", _percentile(profile_frames, "physics-frames", 0.99),
		" frame-p95-ms=", _percentile(profile_frames, "frame", 0.95),
		" frame-p99-ms=", _percentile(profile_frames, "frame", 0.99),
		" cpu-p95-ms=", _percentile(profile_frames, "cpu", 0.95),
		" render-cpu-p95-ms=", _percentile(profile_frames, "render-cpu", 0.95),
		" physics-p95-ms=", _percentile(profile_frames, "physics", 0.95),
		" cpu-p99-ms=", _percentile(profile_frames, "cpu", 0.99),
		" render-cpu-p99-ms=", _percentile(profile_frames, "render-cpu", 0.99),
		" physics-p99-ms=", _percentile(profile_frames, "physics", 0.99),
		" memory-mb=", _percentile(profile_frames, "memory", 0.95),
		" memory-p99-mb=", _percentile(profile_frames, "memory", 0.99),
		" objects-p95=", _percentile(profile_frames, "objects", 0.95),
		" active-physics-p95=", _percentile(
			profile_frames, "active-physics", 0.95
		),
		" collision-pairs-p95=", _percentile(
			profile_frames, "collision-pairs", 0.95
		),
		" islands-p95=", _percentile(profile_frames, "islands", 0.95),
		" draw-calls-p95=", _percentile(profile_frames, "draw-calls", 0.95),
		" draw-calls-p99=", _percentile(profile_frames, "draw-calls", 0.99),
		" gpu-valid-samples=", profile_frames.filter(
			func(sample): return sample.gpu >= 0.0
		).size(),
		" gpu-p95-ms=", _percentile(
			profile_frames.filter(func(sample): return sample.gpu >= 0.0),
			"gpu",
			0.95
		) if profile_frames.any(func(sample): return sample.gpu >= 0.0) else "unavailable",
		" gpu-p99-ms=", _percentile(
			profile_frames.filter(func(sample): return sample.gpu >= 0.0),
			"gpu",
			0.99
		) if profile_frames.any(func(sample): return sample.gpu >= 0.0) else "unavailable",
		" spikes-over-100ms=", profile_frames.filter(
			func(sample): return sample.frame > 100.0
		).size(),
		" repeated-spike-runs=", _repeated_spike_runs(profile_frames),
		" active-viewports=", measured_viewports.size()
	)
	# This wall-time-per-tick includes the rest of the tick-bearing rendered frame; it is not pure solver time.
	var tick_frames := profile_frames.filter(func(sample): return sample["physics-frames"] > 0)
	if not tick_frames.is_empty():
		var per_tick := tick_frames.map(func(sample): return {"wall-per-tick": sample.frame / sample["physics-frames"]})
		print("CAPTURE profile ", name, " actual-tick-bearing-frames=", tick_frames.size(),
			" wall-per-tick-p95-ms=", _percentile(per_tick, "wall-per-tick", 0.95),
			" wall-per-tick-p99-ms=", _percentile(per_tick, "wall-per-tick", 0.99))
	profile_frames.clear()

func _repeated_spike_runs(samples: Array) -> int:
	var runs := 0
	var current_run := 0
	for sample in samples:
		var spiked: bool = sample.frame > 100.0
		if spiked:
			current_run += 1
		elif current_run > 1:
			runs += 1
			current_run = 0
		elif current_run == 1:
			current_run = 0
	if current_run > 1:
		runs += 1
	return runs


func _run(bay) -> void:
	await _frames(30)
	var bay_name: String = bay.name
	initial_bay_name = bay_name
	var saved_game: Dictionary = {}
	var i := 0
	for s in shots:
		var impact_piece: RigidBody3D = null
		var tow_crush: Dictionary = {}
		var impact = s.get("impact", {})
		await _press(s.get("setup", []), s.get("expect_reload", false))
		if s.get("expect_reload", false):
			saved_game = await _await_saved_game(1, bay)
			if saved_game.is_empty():
				get_tree().quit(1)
				return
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
		if s.has("impact"):
			impact = s.impact
			impact_piece = _impact_piece(bay, impact)
		if s.get("wait_for_ring", false):
			var ring = bay.get_node("Ring")
			while not ring.IsBuilt:
				await get_tree().process_frame
		profile_name = str(s.get("name", "shot"))
		if profile_name == "cold-launch":
			launch_physics_frame = Engine.get_physics_frames()
		profile_tick = Time.get_ticks_usec()
		var reload_requested_at := Time.get_ticks_msec()
		profile_physics_frame = Engine.get_physics_frames()
		await _press(s.get("press", []), s.get("expect_reload", false))
		if s.has("tow_crush"):
			var ring = bay.get_node("Ring")
			var shuttle = bay.get_node("Shuttle")
			var wreck := _nearest_wreck(shuttle.global_position, _wreck_bodies(ring))
			if wreck == null or shuttle.TowedMass <= 0.0 \
					or not is_equal_approx(wreck.mass, shuttle.TowedMass):
				push_error("CAPTURE tow crush miss: normal tow lock did not hold a wreck")
				get_tree().quit(1)
				return
			var readout: Label = bay.get_node("ShuttleHud/Tow/Box/Wreck")
			var before := _tow_crush_reading(readout.text, "before")
			tow_crush = _add_tow_crush_rock(bay, shuttle, wreck, s.tow_crush)
			if tow_crush.is_empty() or before.is_empty():
				get_tree().quit(1)
				return
			tow_crush.before = before
			tow_crush.initial_crushed = before.get("crushed", -1)
			print("CAPTURE tow-crush before: contact=false crushed=", before.crushed,
				" value=", before.value, " displayed=", before.text)
		for action in s.get("hold", []):
			Input.action_press(action)
		await _press(s.get("press_held", []))
		if s.has("flight_waypoints"):
			if not await _fly_waypoints(bay, s.flight_waypoints, int(s.wait)):
				push_error("CAPTURE route miss %s: waypoint not reached" % s.name)
				get_tree().quit(1)
				return
		else:
			await _frames(int(s.get("wait", 20)))
		await _press(s.get("finish_press", []))
		if s.get("expect_reload", false):
			if not await _wait_reload(bay_name, bay_id, reload_requested_at):
				get_tree().quit(1)
				return
		profile_name = ""
		_report_profile(str(s.get("name", "shot")))
		bay = get_node_or_null(bay_name)
		if bay == null:
			push_error("CAPTURE route miss %s: bay is missing after input" % [s.get("name", "shot")])
			get_tree().quit(1)
			return
		if bay.get_instance_id() != bay_id:
			if s.has("eye"):
				_place(bay, s)
			_measure_viewports()
		bay.get_node("SaveDesk").Folder = out_dir.path_join("saves")
		var shuttle = bay.get_node("Shuttle")
		if s.get("minimum_pad_clearance", 0.0) > 0.0:
			_expect_above(
				shuttle.global_position.y - pad_position.y,
				float(s.minimum_pad_clearance),
				"vertical pad clearance",
				s
			)
		if s.get("maximum_pad_distance", 0.0) > 0.0:
			_expect_below(
				shuttle.global_position.distance_to(pad_position),
				float(s.maximum_pad_distance),
				"return distance to pad",
				s
			)
		var ring = bay.get_node("Ring")
		var wrecks := _wreck_bodies(ring)
		if s.get("expect_ring_ready", false) and (not ring.IsBuilt or wrecks.size() != 10 or ring_ready_ticks < 0
				 or ring_ready_ticks > 2000):
			push_error("CAPTURE route miss %s: completed ten-wreck ring must be ready within fastest approach budget, without waiting" % s.name)
			get_tree().quit(1)
			return
		var shuttle_hud = bay.get_node("ShuttleHud")
		if s.has("tow_crush"):
			var after := _tow_crush_reading(shuttle_hud.get_node("Tow/Box/Wreck").text, "after")
			var contacted: bool = tow_crush.contact.rock
			print("CAPTURE tow-crush after: contact=", contacted,
				" wreck-position=", tow_crush.wreck.global_position,
				" rock-position=", tow_crush.rock.global_position,
				" wreck-velocity=", tow_crush.wreck.linear_velocity,
				" crushed=", after.get("crushed", -1), " value=", after.get("value", -1),
				" displayed=", after.get("text", ""))
			if not contacted or after.is_empty() \
					or after.crushed <= tow_crush.initial_crushed \
					or after.value >= tow_crush.before.value:
				push_error("CAPTURE tow crush miss %s: contact, increased crushed parts and lower displayed value required" % s.name)
		print(
			"CAPTURE route ", s.get("name", "shot"),
			": flight-status=", shuttle_hud.get_node("Status").text,
			" shuttle-position=", shuttle.global_position,
			" ring-distance=", shuttle.global_position.distance_to(ring.global_position),
			" ring-ready=", ring.IsBuilt,
			" wrecks=", wrecks.size(),
			" tow-visible=", shuttle_hud.get_node("Tow").visible,
			" tow-reading=", shuttle_hud.get_node("Tow/Box/Wreck").text,
			" towed-mass=", shuttle.TowedMass,
			" notice=", shuttle_hud.get_node("Notice").text,
			" long-range-visible=", shuttle_hud.get_node("Scans/LongRangePanel").visible,
			" close-pass-visible=", shuttle_hud.get_node("Scans/ClosePassPanel").visible,
			" pad-distance=", shuttle.global_position.distance_to(pad_position)
		)
		if s.get("minimum_pad_distance", 0.0) > 0.0:
			_expect_above(
				shuttle.global_position.distance_to(pad_position),
				float(s.minimum_pad_distance), "outbound distance from pad", s
			)
		if s.get("maximum_ring_distance", 0.0) > 0.0:
			_expect_below(
				shuttle.global_position.distance_to(ring.global_position),
				float(s.maximum_ring_distance), "distance to ring", s
			)
		if s.get("maximum_wreck_distance", 0.0) > 0.0:
			if wrecks.is_empty():
				push_error("CAPTURE route miss %s: no real wreck" % [s.get("name", "shot")])
			else:
				_expect_below(
					_nearest_wreck_distance(shuttle.global_position, wrecks),
					float(s.maximum_wreck_distance), "nearest wreck distance", s
				)
		if s.get("expect_scan", false):
			var long_range = shuttle_hud.get_node("Scans/LongRangePanel/Box/LongRange")
			var close_pass = shuttle_hud.get_node("Scans/ClosePassPanel/ClosePass")
			if not shuttle_hud.get_node("Scans/LongRangePanel").visible \
					or not shuttle_hud.get_node("Scans/ClosePassPanel").visible \
					or bay.get_node("Shuttle").Passing \
					or long_range.text.count("\n") < 2 \
					or close_pass.text.count("\n") < 2:
				push_error(
					"CAPTURE scan miss %s: completed long-range and close-pass readings are required"
					% [s.get("name", "shot")]
				)
		if s.get("expect_tow", false):
			if not shuttle_hud.get_node("Tow").visible or not bay.get_node("Shuttle/TowBeam").visible \
					or shuttle.TowedMass <= 0.0 or wrecks.is_empty():
				push_error(
					"CAPTURE tow miss %s: no wreck with mass is attached"
					% [s.get("name", "shot")]
				)
		if s.get("expect_tow_released", false):
			if shuttle.TowedMass != 0.0 or shuttle_hud.get_node("Tow").visible \
					or bay.get_node("Shuttle/TowBeam").visible:
				push_error("CAPTURE tow miss %s: wreck was not released" % s.name)
		if s.get("expect_docked", false):
			if not shuttle_hud.get_node("Status").text.begins_with("Shuttle, on its pad") \
					or shuttle_hud.get_node("Status").visible \
					or shuttle.global_position.distance_to(pad_position) > 1.0:
				push_error("CAPTURE dock miss %s: shuttle is not parked at its pad" % [s.get("name", "shot")])
		if is_instance_valid(impact_piece) and s.get("aim_impact", false):
			var aim_impact = s.impact
			var part_key = aim_impact.get("part", "")
			var target = _impact_target(impact_piece, part_key)
			if target != null:
				if s.has("capture_eye"):
					bay.get_node("EvaPlayer/Camera").look_at_from_position(_v(s.capture_eye), target.global_transform * target.mesh.get_aabb().get_center())
				else:
					bay.get_node("EvaPlayer").look_at(target.global_position)
		if s.get("expect_exit", false) and bay.get_node("ShuttleHud/Status").visible:
			push_error("CAPTURE exit miss %s: player remains aboard the shuttle" % [s.get("name", "shot")])
		if s.get("expect_reload", false):
			if not await _verify_restored_save(saved_game, ring, wrecks.size()):
				get_tree().quit(1)
				return
		var img := get_viewport().get_texture().get_image()
		var path: String = out_dir.path_join("%02d-%s.png" % [i, s.get("name", "shot")])
		img.save_png(path)
		print("CAPTURE saved ", path)
		var hud = bay.get_node("Hud")
		print("CAPTURE tool ", s.get("name", "shot"), ": ", hud.Tool.text)
		_capture_state(bay.Stores, s)
		Sight.check(bay, str(s.get("name", "shot")), str(s.get("shows", "")))
		for action in s.get("hold", []):
			Input.action_release(action)
		bay.get_node("EvaPlayer/Camera").global_transform = bay.get_node("EvaPlayer").global_transform
		i += 1
	get_tree().quit()

# A C# StoryWorld is not a Variant. Check the actual JSON written by the
# normal save key on each side of a real replacement, not an inaccessible C# object.
# Wait for the real save input and disk write, never synthesize or retry it.
func _await_saved_game(expected_count: int, bay) -> Dictionary:
	var folder := out_dir.path_join("saves")
	var started := Time.get_ticks_msec()
	while Time.get_ticks_msec() - started < 5000:
		if DirAccess.dir_exists_absolute(folder) and DirAccess.get_files_at(folder).size() >= expected_count:
			print("CAPTURE route save-ready: files=", expected_count, " elapsed-ms=", Time.get_ticks_msec() - started)
			return _read_save(expected_count)
		await get_tree().process_frame
	print("CAPTURE route save notice: ", bay.get_node("Hud/RescueNotice").text)
	push_error("CAPTURE save miss: actual save did not create %d files within 5s" % expected_count)
	return {}


func _read_save(expected_count: int) -> Dictionary:
	var folder := out_dir.path_join("saves")
	var files := DirAccess.get_files_at(folder)
	if files.size() != expected_count:
		push_error("CAPTURE save miss: expected %d files, found %d" % [expected_count, files.size()])
		return {}
	files.sort()
	var saved = JSON.parse_string(FileAccess.get_file_as_string(folder.path_join(files[-1])))
	if not saved is Dictionary or not saved.get("Ring") is Dictionary:
		push_error("CAPTURE save miss: persisted completed ring required")
		return {}
	var story = JSON.parse_string(FileAccess.get_file_as_string("res://Data/story.json"))
	if saved.get("WorldSeed") != story.world_seed or not saved.Ring.get("Wrecks") is Array \
			or saved.Ring.Wrecks.is_empty():
		push_error("CAPTURE save miss: expected world seed and real wrecks")
		return {}
	return saved


func _wait_reload(bay_name: String, old_id: int, started: int) -> bool:
	# A deferred restore can build ten large wrecks over many rendered frames.
	# Bound actual wall time, not the number of frames a fast renderer produces.
	var next_report := Time.get_ticks_msec()
	while Time.get_ticks_msec() - started < 120000:
		var fresh = get_node_or_null(bay_name)
		if fresh != null and fresh.get_instance_id() != old_id:
			var notice: String = fresh.get_node("Hud/RescueNotice").text
			var ring = fresh.get_node("Ring")
			if notice.begins_with("Loaded day ") and ring.IsBuilt:
				print("CAPTURE route reload-ready: elapsed-ms-from-load-press=", Time.get_ticks_msec() - started)
				return true
			if Time.get_ticks_msec() >= next_report:
				print("CAPTURE route reload-progress: elapsed-ms=", Time.get_ticks_msec() - started,
					" physical-wrecks=", _wreck_bodies(ring).size(), " ready=", ring.IsBuilt)
				next_report = Time.get_ticks_msec() + 2000
		await get_tree().process_frame
	push_error("CAPTURE reload miss: new bay with completed ring and loaded notice required within 120s")
	return false


func _verify_restored_save(before: Dictionary, ring, body_count: int) -> bool:
	if not ring.IsBuilt or body_count != before.Ring.Wrecks.size():
		push_error("CAPTURE reload miss: restored physical wreck count differs")
		return false
	await _press(["save_game"], true)
	var after := await _await_saved_game(2, ring.get_parent())
	if after.is_empty():
		return false
	var before_seeds: Array = before.Ring.Wrecks.map(func(wreck): return wreck.Seed)
	var after_seeds: Array = after.Ring.Wrecks.map(func(wreck): return wreck.Seed)
	if before.WorldSeed != after.WorldSeed or before_seeds != after_seeds \
			or before.Ring.NextSeed != after.Ring.NextSeed:
		push_error("CAPTURE reload miss: saved world/ring identities changed")
		return false
	print("CAPTURE state reload: before-seed=", before.WorldSeed, " after-seed=", after.WorldSeed,
		" wreck-seeds=", after_seeds, " physical-wrecks=", body_count, " next-seed=", after.Ring.NextSeed)
	return true


# These waypoint controls send only ordinary player thrust and brake actions.
# They neither move nor turn the shuttle directly. Scan and close pass use
# the game's normal input events; the in-game pass pilot handles its own turn.
func _flight_thrust(offset: Vector3, velocity: Vector3, basis: Basis) -> Vector3:
	var speed := minf(40.0, sqrt(2.0 * 6.0 * offset.length()))
	var desired := offset.normalized() * speed
	var correction := (desired - velocity) / 4.0
	return (basis.inverse() * correction).limit_length()


func _flight_action(negative: String, positive: String, strength: float) -> void:
	Input.action_release(negative)
	Input.action_release(positive)
	if strength < 0:
		Input.action_press(negative, -strength)
	elif strength > 0:
		Input.action_press(positive, strength)


func _flight_inputs(thrust: Vector3) -> void:
	_flight_action("thrust_left", "thrust_right", thrust.x)
	_flight_action("thrust_down", "thrust_up", thrust.y)
	_flight_action("thrust_forward", "thrust_back", thrust.z)


func _flight_target(bay, name: String) -> Vector3:
	match name:
		"ring-approach":
			return bay.get_node("Ring").global_position + Vector3(0, 0, 140)
		"pad-above":
			return pad_position + Vector3(0, 200, 0)
		"pad-approach":
			return pad_position + Vector3(0, 12, 0)
	return Vector3.INF


func _fly_waypoints(bay, names, budget: int) -> bool:
	var craft: CharacterBody3D = bay.get_node("Shuttle")
	var ring = bay.get_node("Ring")
	var admission_reported := false
	for name in names:
		var target := _flight_target(bay, name)
		while budget >= 6 and target.is_finite():
			var offset := target - craft.global_position
			if offset.length() <= 5.0 and craft.velocity.length() <= 1.0:
				break
			Input.action_release("brake")
			_flight_inputs(_flight_thrust(offset, craft.velocity, craft.global_basis))
			if offset.length() <= 4.0:
				_flight_inputs(Vector3.ZERO)
				Input.action_press("brake")
			await _frames(6)
			# The seed-1 conservative collision admission radius is under 1400 m. Require the complete physical ring
			# before the shuttle enters a conservative 1400 m approach radius, without pausing the flight.
			if name == "ring-approach" and not admission_reported \
					and craft.global_position.distance_to(ring.global_position) < 1400.0:
				if not ring.IsBuilt or _wreck_bodies(ring).size() != 10:
					push_error("CAPTURE route miss: approached an incomplete ring")
					_flight_inputs(Vector3.ZERO)
					Input.action_release("brake")
					return false
				admission_reported = true
				print("CAPTURE route admission: complete physical ring before 1400m approach, pad-distance=",
					craft.global_position.distance_to(pad_position))
			budget -= 6
		_flight_inputs(Vector3.ZERO)
		Input.action_release("brake")
		if not target.is_finite() or craft.global_position.distance_to(target) > 5.0 \
				or craft.velocity.length() > 1.0:
			return false
		print("CAPTURE route waypoint ", name, ": position=", craft.global_position,
			" speed=", craft.velocity.length())
	return true


# Older projects may predate the primitive bridge. Render their ordinary
# shots, but never invent state or pass a requested numeric assertion.
func _capture_state(stores, shot) -> void:
	var name := str(shot.get("name", "shot"))
	if not stores.has_method("CaptureHealth") or not stores.has_method("CaptureMedicalTreatments"):
		print("CAPTURE state ", name, ": unavailable (older project)")
		if shot.has("expect_health") or shot.has("expect_treatments"):
			push_error("CAPTURE state miss %s: primitive state unavailable" % name)
		return
	var health: float = stores.CaptureHealth()
	var treatments: float = stores.CaptureMedicalTreatments()
	print("CAPTURE state ", name, ": health ", health,
		"; medical treatments ", treatments)
	if shot.has("expect_health") and not is_equal_approx(health, float(shot.expect_health)):
		push_error("CAPTURE health miss %s: expected %s" % [name, shot.expect_health])
	if shot.has("expect_treatments") and not is_equal_approx(treatments, float(shot.expect_treatments)):
		push_error("CAPTURE treatment miss %s: expected %s" % [name, shot.expect_treatments])


func _frames(n: int) -> void:
	for k in n:
		await get_tree().physics_frame


func _expect_above(actual: float, limit: float, label: String, shot) -> void:
	if actual <= limit:
		push_error(
			"CAPTURE route miss %s: %s %.1f is not above %.1f"
			% [shot.get("name", "shot"), label, actual, limit]
		)


func _expect_below(actual: float, limit: float, label: String, shot) -> void:
	if actual >= limit:
		push_error(
			"CAPTURE route miss %s: %s %.1f is not below %.1f"
			% [shot.get("name", "shot"), label, actual, limit]
		)
