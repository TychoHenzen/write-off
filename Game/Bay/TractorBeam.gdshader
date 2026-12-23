// A tractor beam: a soft glowing shaft, brightest along its middle, with rings
// of light running along it. The mesh's V runs along the beam, and each beam
// sets its length in metres, so the rings keep their spacing on any beam.
// A negative ring_speed runs the rings the other way. The mesh is one metre
// long along Y, so a beam can dim from its -Y end to its +Y end. fade_end is
// how bright the beam glows at the +Y end against the -Y end, gone_at is how
// far along the beam it reaches that (1.0 is the +Y end, 0.8 is four fifths of
// the way), and fade_power bends the dimming: 1.0 dims in a straight line, and
// more dims fast near the -Y end and slowly after. The defaults leave the beam
// as bright all the way along, and the fade runs in linear light, so a beam
// that must look gone needs a power well above 1.0, because the screen shows
// even a small share of the glow as much more.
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
uniform float gone_at : hint_range(0.01, 1.0) = 1.0;
uniform float fade_power : hint_range(1.0, 8.0) = 1.0;
instance uniform float beam_length = 1.0;

varying float along;

void vertex() {
	along = VERTEX.y + 0.5;
}

void fragment() {
	float facing = abs(dot(NORMAL, VIEW));
	float run = (UV.y * beam_length + TIME * ring_speed) / ring_spacing;
	float ring = pow(0.5 + 0.5 * sin(run * TAU), ring_sharpness);
	float left = 1.0 - min(along / gone_at, 1.0);
	float fade = mix(1.0, fade_end, 1.0 - pow(left, fade_power));
	ALBEDO = colour * strength * (1.0 + ring_glow * ring) * fade;
	// Scale ALPHA, never assign it: its start value is 1.0 - the instance's
	// transparency, which is how BeamsOut puts a beam out when the station is dark.
	ALPHA *= facing * facing;
}
