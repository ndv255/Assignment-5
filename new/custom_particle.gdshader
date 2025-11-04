shader_type canvas_item;

// wave distortion strength (tweakable from script/inspector)
uniform float wave_intensity : hint_range(0.0, 1.0) = 0.12;

// gradient colors (editable from script/inspector)
uniform vec4 color_start : source_color = vec4(1.0, 0.5, 0.0, 1.0); // orange
uniform vec4 color_end   : source_color = vec4(1.0, 0.0, 0.5, 1.0); // magenta/pink

// how fast the waves move
uniform float wave_speed = 3.0;
// how many waves along the particle vertically
uniform float wave_freq = 10.0;

void fragment() {
    // base UV for the particle quad (0..1)
    vec2 uv = UV;

    // Add a Y-dependent wave to the X coordinate, Animated by built-in TIME
    // TIME is a built-in float that increases each second
    float t = TIME * wave_speed;
    uv.x += sin(uv.y * wave_freq + t) * wave_intensity;

    // sample the particle texture
    vec4 tex = texture(TEXTURE, uv);

    // gradient by vertical coordinate. clamp to make it safe
    float g = clamp(uv.y, 0.0, 1.0);
    vec4 grad = mix(color_start, color_end, g);

    // final color combines texture alpha and gradient color
    // multiply rgb by gradient and preserve alpha from texture * gradient alpha
    vec4 out_col = vec4(tex.rgb * grad.rgb, tex.a * grad.a);

    COLOR = out_col;
}
