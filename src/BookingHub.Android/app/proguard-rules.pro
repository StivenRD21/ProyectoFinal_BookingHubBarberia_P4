# Reglas específicas de R8 para la app.
-keepattributes Signature,RuntimeVisibleAnnotations,RuntimeVisibleParameterAnnotations,AnnotationDefault
-keep class com.bookinghub.app.data.model.** { *; }
-keep class com.bookinghub.app.util.ClienteSesion { *; }
-keepclassmembers,allowshrinking,allowobfuscation interface * {
    @retrofit2.http.* <methods>;
}
