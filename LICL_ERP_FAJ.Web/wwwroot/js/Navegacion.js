// Objeto con rutas configuradas para cada ítem de menú
const rutasMenu = {
    "Inicio": "../main/P_MenuPrincipal001.aspx",
    "Proveedor": "P_Proveedor_Faj_01.aspx",
    // Puedes seguir agregando más rutas según tus necesidades
    //"Clientes": "P_Clientes.aspx",
    //"Productos": "P_Productos.aspx"
    "Empleado_Inicio": "../../../main/P_MenuPrincipal001.aspx",
    "Empleado": "p_empleados.aspx",
};

// Función genérica para redireccionar
function navegarAPagina(nombreMenu) {
    const ruta = rutasMenu[nombreMenu];
    if (ruta) {
        window.location.href = ruta;
    } else {
        MENSAJE_ERROR("No se puede acceder a este Sitio");

    }
}
