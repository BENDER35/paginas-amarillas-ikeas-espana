#!/usr/bin/env bash
# Compila la versión Java (Linux) y deja un ejecutable listo para usar.
# Requisitos: JDK 17 o superior (javac/java). Sin dependencias externas.
set -eu
cd "$(dirname "$0")"
mkdir -p build
javac -encoding UTF-8 -d build PaginasAmarillasIkeaEspana.java DatosEmergencia.java
# El lanzador busca datos/datos.json en el proyecto y, si no lo encuentra,
# el programa usa los datos incrustados de emergencia.
cat > paginas-amarillas-ikea-espana <<'EOF'
#!/usr/bin/env bash
DIR="$(cd "$(dirname "$0")" && pwd)"
export PAGINAS_IKEA_ESPANA_JSON="${PAGINAS_IKEA_ESPANA_JSON:-$DIR/../datos/datos.json}"
# Si el JSON externo no existe, el programa usará los datos incrustados.
[ -f "$PAGINAS_IKEA_ESPANA_JSON" ] || unset PAGINAS_IKEA_ESPANA_JSON
exec java -cp "$DIR/build" PaginasAmarillasIkeaEspana "$@"
EOF
chmod +x paginas-amarillas-ikea-espana
echo "Compilado. Prueba:  ./paginas-amarillas-ikea-espana --buscar asturias"
