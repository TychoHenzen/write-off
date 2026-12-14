// A guide light of the approach corridor: a bead that glows brightest as a
// pulse of light runs by on its way in to the capture zone, so the lights show
// the pilot which way to fly. Each instance carries in INSTANCE_CUSTOM.r how
// far down the corridor it stands, from 0 at the pair nearest the zone to 1
// at the farthest.
shader_type spatial;
render_mode unshaded, shadows_disabled;

uniform vec3 colour : source_color = vec3(1.0, 0.65, 0.1);
uniform float pulses = 3.0;
uniform float pulse_speed = 0.6;
uniform float dim = 0.25;

varying float down_corridor;

void vertex() {
	down_corridor = INSTANCE_CUSTOM.r;
}

void fragment() {
	float since_pulse = fract(down_corridor * pulses + TIME * pulse_speed);
	float glow = dim + (1.0 - dim) * exp(-6.0 * since_pulse);
	ALBEDO = colour * glow;
}
