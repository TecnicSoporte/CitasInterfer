# Sacffold-DbContext
Scaffold-DbContext -Force "Name=CitasCoperexCon" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models -Context CitasCoperexContext

 ## 📖 Documentación

  Para ver la documentación completa del proyecto:

  1. Instalar DocFX:
     ```bash
     dotnet tool install -g docfx

  2. Generar y servir documentación:
  cd CitasCoperex/Docs
  docfx --serve
  3. Abrir en navegador: http://localhost:8080 o http://localhost:8090

  La documentación incluye:
  - Guías de desarrollo
  - API Reference completa
  - Ejemplos de uso
  - Documentación de DTOs y servicios

  ---

  ## 🚀 Para Integración Continua (CI/CD)

  Si quieren automatizar la generación:

  ```yaml
  # GitHub Actions / Azure DevOps
  - name: Generate Documentation
    run: |
      dotnet tool install -g docfx
      cd CitasCoperex/Docs
      docfx build