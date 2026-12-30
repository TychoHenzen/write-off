extends SceneTree
# Run headless in an empty project containing capture.gd and sight.gd next to
# this file. The expected miss diagnostics exercise capture without a bay.
const Capture := preload("capture.gd")


func _initialize() -> void:
	var capture := Capture.new()
	var piece := RigidBody3D.new()
	var mesh := MeshInstance3D.new()
	mesh.name = "console-mesh"
	mesh.mesh = BoxMesh.new()
	piece.add_child(mesh)
	var wrong_type := Node3D.new()
	wrong_type.name = "wrong-mesh"
	piece.add_child(wrong_type)
	var missed: bool = (
		capture._impact_target(piece, null) == null
		and capture._impact_target(piece, "") == null
		and capture._impact_target(piece, "missing") == null
		and capture._impact_target(piece, "wrong") == null
	)
	var hit: bool = capture._impact_target(piece, "console") == mesh
	piece.free()
	capture.free()
	if not missed or not hit:
		push_error("CAPTURE impact target fixture failed")
		quit(1)
		return
	print("CAPTURE impact target fixture passed")
	quit()
