shader_type canvas_item;

uniform sampler2D signal_data : filter_nearest;
uniform float line_thickness = 2.0;
uniform vec4 line_color : source_color = vec4(0.0, 1.0, 0.0, 1.0);
uniform float amplitude = 0.8;
uniform int buffer_size = 512;

// Exact node resolution in pixels
uniform vec2 rect_size = vec2(1024.0, 600.0);

float get_y(int index, float height) {
    index = clamp(index, 0, buffer_size - 1);
    float val = texelFetch(signal_data, ivec2(index, 0), 0).r;
    return ((val - 0.5) * amplitude + 0.5) * height;
}

void fragment() {
    vec2 px = UV * rect_size;
    float step_x = rect_size.x / float(buffer_size);
    
    int i = int(floor(px.x / step_x));
    
    float y_curr = get_y(i, rect_size.y);
    float y_prev = get_y(i - 1, rect_size.y);
    float y_next = get_y(i + 1, rect_size.y);
    
    float x_left = float(i) * step_x;
    float x_right = float(i + 1) * step_x;
    
    // SDF Horizontal Segment
    float dx_h = max(0.0, max(x_left - px.x, px.x - x_right));
    float dy_h = px.y - y_curr;
    float dist = sqrt(dx_h * dx_h + dy_h * dy_h);
    
    // SDF Left Vertical Segment
    float min_yl = min(y_prev, y_curr);
    float max_yl = max(y_prev, y_curr);
    float dy_vl = max(0.0, max(min_yl - px.y, px.y - max_yl));
    float dx_vl = px.x - x_left;
    dist = min(dist, sqrt(dx_vl * dx_vl + dy_vl * dy_vl));
    
    // SDF Right Vertical Segment
    float min_yr = min(y_curr, y_next);
    float max_yr = max(y_curr, y_next);
    float dy_vr = max(0.0, max(min_yr - px.y, px.y - max_yr));
    float dx_vr = px.x - x_right;
    dist = min(dist, sqrt(dx_vr * dx_vr + dy_vr * dy_vr));
    
    // Anti-aliasing using exact pixel metrics
    float alpha = 1.0 - smoothstep(line_thickness - 1.0, line_thickness + 0.5, dist);
    COLOR = vec4(line_color.rgb, alpha * line_color.a);
}