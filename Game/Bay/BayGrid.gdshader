// Graybox walls: a world-space grid, so the player can see their own drift, and a tint per wall axis, so they can
// tell which way is which after a roll.
shader_type spatial;

uniform vec3 side_tint : source_color = vec3(0.36, 0.40, 0.46);
uniform vec3 deck_tint : source_color = vec3(0.42, 0.42, 0.42);
uniform vec3 end_tint : source_color = vec3(0.48, 0.43, 0.36);
uniform vec3 line_color : source_color = vec3(0.75, 0.75, 0.72);
uniform float cell_size = 2.0;
uniform float line_width = 0.05;

varying vec3 world_position;
varying vec3 world_normal;

void vertex() {
	world_position = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
	world_normal = normalize((MODEL_MATRIX * vec4(NORMAL, 0.0)).xyz);
}

void fragment() {
	vec3 facing = step(vec3(0.5), abs(world_normal));
	vec3 to_line = abs(fract(world_position / cell_size + 0.5) - 0.5) * cell_size + facing * cell_size;
	float nearest = min(to_line.x, min(to_line.y, to_line.z));
	float on_line = 1.0 - smoothstep(line_width, line_width + fwidth(nearest), nearest);
	vec3 tint = facing.x * side_tint + facing.y * deck_tint + facing.z * end_tint;
	ALBEDO = mix(tint, line_color, on_line);
	ROUGHNESS = 0.85;
}
