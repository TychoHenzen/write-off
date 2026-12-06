// A tractor beam: a soft glowing shaft, brightest along its middle, with rings
// of light running along it. The mesh's V runs along the beam, and each beam
// sets its length in metres, so the rings keep their spacing on any beam.
// A negative ring_speed runs the rings the other way. The mesh is one metre
// long along Y, so a beam can dim from its -Y end to its +Y end: fade_end is
// how bright the +Y end glows against the -Y end, and the default of 1.0
// leaves the beam as bright all the way along.
shader_type spatial;
render_mode unshaded, blend_add, cull_disabled, depth_draw_never,
	shadows_disabled;

uniform vec3 colour : source_color = vec3(0.35, 0.8, 1.0);
uniform float strength = 0.8;
uniform float ring_spacing = 1.6;
uniform float ring_speed = 1.5;
uniform float ring_glow = 1.5;
uniform float ring_sharpness = 6.0;
uniform float fade_end : hint_range(0.0, 1.0) = 1.0;
instance uniform float beam_length = 1.0;

varying float along;

void vertex() {
	along = VERTEX.y + 0.5;
}

void fragment() {
	float facing = abs(dot(NORMAL, VIEW));
	float run = (UV.y * beam_length + TIME * ring_speed) / ring_spacing;
	float ring = pow(0.5 + 0.5 * sin(run * TAU), ring_sharpness);
	float fade = mix(1.0, fade_end, along);
	ALBEDO = colour * strength * (1.0 + ring_glow * ring) * fade;
	ALPHA = facing * facing;
}
