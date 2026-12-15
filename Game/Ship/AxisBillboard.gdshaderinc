// A sprite that turns about one axis to face the camera, and keeps the scale of its particle: flames stand up on the
// world's Y axis, and the streaks of a jet lie along the way the air goes.
mat4 axis_billboard(mat4 model, mat4 inv_view, vec3 axis) {
	vec3 side = cross(axis, inv_view[2].xyz);
	side = length(side) > 0.001 ? normalize(side) : normalize(inv_view[0].xyz);
	vec3 size = vec3(length(model[0].xyz), length(model[1].xyz), length(model[2].xyz));
	return mat4(vec4(side * size.x, 0.0), vec4(axis * size.y, 0.0), vec4(cross(side, axis) * size.z, 0.0), model[3]);
}
