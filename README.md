# VolumetriX — Detección de Simetría y Cálculo de Volumen

App móvil en **.NET MAUI (C#)** que detecta objetos simétricos con la cámara y calcula
su volumen usando visión por computadora con **OpenCvSharp4**.

---

## 📐 Cómo funciona

```
Imagen de cámara
       │
       ▼
  Pre-procesamiento
  (Gris → Blur → Canny → Dilate)
       │
       ▼
  Detección de Contornos
  (FindContours → contorno más grande)
       │
       ▼
  Análisis de Simetría
  ┌─────────────────────────────────────────┐
  │  Para cada fila Y del bounding box:     │
  │  • mide radio izquierdo (eje → borde)   │
  │  • mide radio derecho  (eje → borde)    │
  │  • score = Σ min(r_izq, r_der)          │
  │           / Σ max(r_izq, r_der)         │
  └─────────────────────────────────────────┘
       │  score ≥ 0.75 → SIMÉTRICO
       ▼
  Cálculo de Volumen — Método de Discos
  ┌─────────────────────────────────────────┐
  │  V = π ∫ [R(y)]² dy                     │
  │  Cada rebanada: dV = π · R_cm² · dy_cm  │
  │  Escala: píxeles → cm (o con referencia) │
  └─────────────────────────────────────────┘
       │
       ▼
  Resultado: cm³, cm², altura, diámetro…
```

---

## 🚀 Requisitos

| Herramienta         | Versión mínima |
|---------------------|----------------|
| Visual Studio 2022  | 17.8+          |
| .NET SDK            | 8.0            |
| MAUI workload       | incluido       |
| Android SDK         | API 24 (7.0)   |
| Xcode (iOS)         | 15+            |

---

## 📦 Instalación

```bash
# 1. Clonar el repositorio
git clone https://github.com/tu-usuario/SymmetryVolumeApp.git
cd SymmetryVolumeApp

# 2. Instalar workload MAUI (si no está)
dotnet workload install maui

# 3. Restaurar paquetes NuGet
dotnet restore

# 4. Compilar y ejecutar en Android
dotnet build -t:Run -f net8.0-android

# Para iOS (requiere Mac + Xcode)
dotnet build -t:Run -f net8.0-ios
```

---

## 🎯 Mejores resultados

Para que la detección sea precisa:

1. **Fondo contrastante** — coloca el objeto sobre una superficie blanca o negra.
2. **Luz uniforme** — evita sombras fuertes en un solo lado.
3. **Objeto centrado** — deja espacio alrededor del objeto.
4. **Referencia de tamaño** — introduce el ancho real del objeto en cm para mayor exactitud.
5. **Objetos ideales**: botellas, vasos, jarrones, pelotas, conos, cilindros.

---

## 🏗 Arquitectura del proyecto

```
SymmetryVolumeApp/
├── Models/
│   └── Models.cs              # DetectionResult, VolumeResult, RadiusSlice…
├── Services/
│   ├── IServices.cs           # Interfaces
│   ├── SymmetryDetectionService.cs  # OpenCV: contornos + simetría
│   ├── VolumeCalculatorService.cs   # Método de discos
│   └── CameraService.cs       # MediaPicker wrapper
├── ViewModels/
│   └── MainViewModel.cs       # MVVM (CommunityToolkit)
├── Views/
│   ├── MainPage.xaml          # UI principal
│   └── MainPage.xaml.cs
├── Converters/
│   └── Converters.cs          # BoolToColor, InverseBool…
├── Platforms/
│   ├── Android/AndroidManifest.xml
│   └── iOS/Info.plist
└── MauiProgram.cs             # DI container
```

---

## 📊 Métricas calculadas

| Métrica            | Descripción                                  |
|--------------------|----------------------------------------------|
| Volumen (cm³)      | Integral de discos a lo largo del eje Y      |
| Volumen (mL / L)   | 1 cm³ = 1 mL                                 |
| Área superficial   | Integral de la curva generatriz (Pappus)     |
| Altura (cm)        | Altura del bounding box en cm                |
| Diámetro máx/mín   | A partir del perfil de radios                |
| Score de simetría  | 0 – 1 (≥ 0.75 = simétrico)                   |

---

## 🔬 Fórmulas

### Método de Discos
```
V = π · Σ R(yᵢ)² · Δy
```
donde `R(yᵢ)` es el radio promedio (px → cm) en la fila `i`.

### Área superficial lateral
```
S = 2π · Σ R̄ᵢ · √(Δy² + ΔR²)   + π·r_top² + π·r_bottom²
```

---

## 📝 Limitaciones conocidas

- La escala de píxeles a cm es aproximada sin objeto de referencia.
- Objetos no rotationally symmetric (ej. una taza con asa) tendrán error.
- El modelo no usa IA/ML para segmentación; depende de bordes definidos.
- Se recomienda fondo neutro para mejor detección de contornos.

---

## 🗺 Roadmap

- [ ] Integrar modelo ONNX (YOLOv8-seg) para segmentación semántica
- [ ] Modo AR con ARCore / ARKit para escala real automática
- [ ] Historial con comparativa de escaneos
- [ ] Exportar resultados a PDF
- [ ] Soporte para objetos no simétricos con reconstrucción 3D

---

Hecho con ❤️ en C# y .NET MAUI
