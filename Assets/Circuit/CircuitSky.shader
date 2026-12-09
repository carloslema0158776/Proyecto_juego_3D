Shader "Juego3d/Pinar Sky"
{
    Properties
    {
        _Zenith ("Zenith", Color) = (0.24, 0.48, 0.67, 1)
        _Horizon ("Horizon", Color) = (0.77, 0.85, 0.84, 1)
        _SunColor ("Sun", Color) = (1.0, 0.87, 0.68, 1)
        _SunDirection ("Sun Direction", Vector) = (-0.40, 0.40, 0.70, 0)
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            CGPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "UnityCG.cginc"
            float4 _Zenith, _Horizon, _SunColor, _SunDirection;

            struct Varyings
            {
                float4 position : SV_POSITION;
                float3 direction : TEXCOORD0;
            };

            Varyings Vert(float4 vertex : POSITION)
            {
                Varyings output;
                output.position = UnityObjectToClipPos(vertex);
                output.direction = vertex.xyz;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float3 direction = normalize(input.direction);
                float elevation = smoothstep(0, 0.78, direction.y);
                float3 sky = lerp(_Horizon.rgb, _Zenith.rgb, elevation);
                float sun = saturate(dot(direction, normalize(_SunDirection.xyz)));
                sky = lerp(sky, _SunColor.rgb, pow(sun, 18) * 0.36);
                return half4(lerp(sky, _SunColor.rgb, smoothstep(0.9984, 0.9989, sun)), 1);
            }
            ENDCG
        }
    }
}
