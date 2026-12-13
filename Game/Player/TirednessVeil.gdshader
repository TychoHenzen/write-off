shader_type canvas_item;
render_mode unshaded;

// The view of a tired player: it softens and darkens at the edges as a wave comes, the dark edge swells and shrinks
// with a slow breath, and a player who dozes off sees almost nothing. Drawn over the 3D view and under the HUD.

uniform sampler2D screen : hint_screen_texture, filter_linear_mipmap, repeat_disable;
// How far the view has softened, from 0 (sharp) to 1 (as soft as it gets).
uniform float haze : hint_range(0.0, 1.0) = 0.0;
// How far the eyes have shut, from 0 (open) to 1 (dozing).
uniform float darkness : hint_range(0.0, 1.0) = 0.0;
// How long one slow breath takes, in seconds.
uniform float breath_seconds = 6.0;
// The mip level the view softens to at full haze. Each level doubles the size of the blur.
uniform float softest_level = 2.6;
// How much the edge of the view darkens at full haze.
uniform float edge_shade = 0.85;
// How much the breath moves the edge of the dark, as a share of the screen.
uniform float breath_reach = 0.12;
// How much of the view a dozing player still sees, so the screen is almost black and not quite.
uniform float glimpse = 0.03;

void fragment() {
	float level = haze * softest_level;
	vec3 colour = textureLod(screen, SCREEN_UV, level).rgb;
	float breath = 0.5 + 0.5 * sin(TIME * TAU / breath_seconds);
	float edge = length((SCREEN_UV - 0.5) * 2.0) / sqrt(2.0);
	float inner = 0.25 + breath_reach * (1.0 - breath);
	float shade = smoothstep(inner, 1.0, edge) * edge_shade * haze;
	colour *= 1.0 - shade;
	colour *= mix(1.0, glimpse, darkness);
	COLOR = vec4(colour, 1.0);
}
