
Shader "DarkGradient" {
	Properties{
		_Color("Main Color", Color) = (1,1,1,1)
		_MainTex("Base (RGB)", 2D) = "white" {}
		
		_GradientColor("Gradient Color", Color) = (0,0,0,0)
		_Height("Height", Float) = 0
		_Stretch("Stretch", Float) = 1
	}
		SubShader{
			Tags { "RenderType" = "Opaque" }
			LOD 200

		CGPROGRAM
		#pragma surface surf Lambert

		sampler2D _MainTex;
		fixed4 _Color;
		
		fixed4 _GradientColor;
		float1 _Height;
		float1 _Stretch;

		struct Input {
			float2 uv_MainTex;
			float3 worldPos;
		};

		void vert(inout appdata_full v, out Input o) {
			UNITY_INITIALIZE_OUTPUT(Input, o);
			o.worldPos = v.vertex.xyz;
		}

		void surf(Input IN, inout SurfaceOutput o) {
			fixed4 c = tex2D(_MainTex, IN.uv_MainTex) *_Color; 

			//Gradient effect:
			o.Albedo = clamp(lerp(c.rgb, _GradientColor, (IN.worldPos.y / _Stretch) -_Height), _GradientColor, c.rgb);
			o.Alpha = c.a;
		}
		ENDCG
	}
	Fallback "Legacy Shaders/Diffuse"
}

