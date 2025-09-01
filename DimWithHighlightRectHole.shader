Shader "UI/DimWithHighlightRectHole"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Color ("Dim Color", Color) = (0,0,0,0.7)
        _Rect ("Highlight Rect (left, bottom, right, top)", Vector) = (0.4,0.4,0.6,0.6)
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            sampler2D _MainTex;
            fixed4 _Color;
            float4 _Rect;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 col = _Color;
                if (i.uv.x > _Rect.x && i.uv.x < _Rect.z && i.uv.y > _Rect.y && i.uv.y < _Rect.w)
                {
                    col.a = 0; // Transparent hole
                }
                return col;
            }
            ENDCG
        }
    }
}