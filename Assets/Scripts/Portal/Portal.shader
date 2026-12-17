Shader "Custom/DepthMask"
{
    SubShader {
        Tags { "RenderType"="Opaque" "Queue"="Geometry-2" }
        ColorMask 0
        ZWrite Off
        Stencil {
            Ref 1
            Comp Always
            Pass Replace
            Fail Keep
        }
        Pass {}
    }
}