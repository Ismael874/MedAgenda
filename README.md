# MedAgenda

Proyecto WPF simple para registrar lecturas médicas y enviar alertas básicas.

Características incluidas:
- Registro de presión arterial, frecuencia cardiaca, glucosa, y síntomas.
- Almacenamiento local en `Data/meddata.json` (JSON simple).
- Alertas simples cuando los valores exceden umbrales.
- Recordatorios demo (mensaje cada X segundos).
- Botón SOS que muestra un aviso simple.

Instrucciones rápidas:

1. Abrir la carpeta `MedAgenda` en Visual Studio o desde terminal.
2. Restaurar/añadir paquetes si desea añadir gráficos más avanzados (opcional):

```powershell
cd .\MedAgenda
dotnet restore
```

3. Para añadir soporte de gráficos con OxyPlot (opcional):

```powershell
dotnet add package OxyPlot.Wpf
```

4. Ejecutar en Visual Studio o desde terminal:

```powershell
dotnet run --project .\MedAgenda.csproj
```

Notas:
- Este proyecto es una plantilla mínima. Recomiendo añadir validaciones, autenticación, cifrado de datos (p.ej. para información médica) y sincronización si lo va a usar en producción.
