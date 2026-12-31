extends SceneTree
# Copy this script, ../capture.gd and ../sight.gd into a minimal Godot project
# to check the shared capture helpers without loading the game.
const Capture := preload("../capture.gd")


func _initialize() -> void:
	_probe.call_deferred()


func _probe() -> void:
	var capture := Capture.new()
	var ring := Node3D.new()
	root.add_child(ring)
	ring.position = Vector3(100, 20, -50)
	var fixed_body := StaticBody3D.new()
	ring.add_child(fixed_body)
	var visual := MeshInstance3D.new()
	ring.add_child(visual)
	var nested := Node3D.new()
	ring.add_child(nested)
	nested.add_child(RigidBody3D.new())

	if not capture._wreck_bodies(ring).is_empty():
		_fail("static, visual and nested bodies must not count as real ring wrecks")
		return
	if not is_inf(capture._nearest_wreck_distance(Vector3.ZERO, capture._wreck_bodies(ring))):
		_fail("no real wreck must not produce a finite distance")
		return

	var first := _wreck(ring, Vector3(10, 0, 0), Vector3(2, 0, 0))
	var second := _wreck(ring, Vector3(30, 0, 0), Vector3(-3, 0, 0))
	var bodies := capture._wreck_bodies(ring)
	if bodies != [first, second]:
		_fail("real immediate rigid bodies must be counted in ring order")
		return
	if capture._nearest_wreck(Vector3.ZERO, []) != null:
		_fail("empty ring must not provide a target for alignment")
		return
	if capture._nearest_wreck(Vector3(120, 20, -50), bodies) != second:
		_fail("closest physical wreck must also be the alignment target")
		return
	var distance := capture._nearest_wreck_distance(Vector3(120, 20, -50), bodies)
	if not is_equal_approx(distance, 7.0):
		_fail("distance must use the actual closest body's transformed center of mass")
		return

	var heading := Basis(Vector3.UP, PI / 2.0)
	var offset := Vector3(0, 0, 1000)
	var thrust := capture._flight_thrust(offset, Vector3.ZERO, heading)
	if not (heading * thrust).is_equal_approx(Vector3.BACK):
		_fail("return thrust must follow actual local axes after the game turns")
		return
	var slowing := capture._flight_thrust(Vector3.BACK, Vector3.BACK * 40, heading)
	if not (heading * slowing).is_equal_approx(Vector3.FORWARD):
		_fail("waypoint thrust must counter excessive closing velocity")
		return

	var viewport := SubViewport.new()
	root.add_child(viewport)
	capture.measured_viewports = [viewport]
	viewport.free()
	if capture._gpu_time() != -1.0:
		_fail("freed scene viewport must produce an unavailable GPU sample")
		return

	capture.free()
	ring.free()
	print("CAPTURE_ROUTE_PROBE PASS: physical wreck count, empty rejection distance, ",
		"transformed center, local flight axes, stopping thrust, invalid viewport")
	quit(0)


func _wreck(ring: Node3D, at: Vector3, center: Vector3) -> RigidBody3D:
	var body := RigidBody3D.new()
	body.freeze = true
	body.center_of_mass_mode = RigidBody3D.CENTER_OF_MASS_MODE_CUSTOM
	body.center_of_mass = center
	ring.add_child(body)
	body.position = at
	return body


func _fail(reason: String) -> void:
	push_error(reason)
	quit(1)
