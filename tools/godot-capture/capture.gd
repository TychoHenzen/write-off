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
# A shot is { "name", "eye", "target", "ship_frame", "press", "hold", "wait" }.
# "eye" and "target" place the player and aim the camera, in world
# coordinates, or in the ship's frame when "ship_frame" is true. "press" taps
# input actions in order, "hold" keeps actions down while the frame is taken,
# and "wait" is the number of physics frames before the capture (20 when
# left out). The player spawns at (0,0,35) and the ship sits at (0,-6,-10).

const OFF_SCREEN := Vector2i(-20000, -20000)

var shots := []
var out_dir := "user://capture"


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
	var i := 0
	for s in shots:
		if s.has("eye"):
			_place(bay, s)
		await _press(s.get("press", []))
		for action in s.get("hold", []):
			Input.action_press(action)
		await _frames(int(s.get("wait", 20)))
		var img := get_viewport().get_texture().get_image()
		var path: String = out_dir.path_join("%02d-%s.png" % [i, s.get("name", "shot")])
		img.save_png(path)
		print("CAPTURE saved ", path)
		for action in s.get("hold", []):
			Input.action_release(action)
		i += 1
	get_tree().quit()


func _frames(n: int) -> void:
	for k in n:
		await get_tree().physics_frame
