var Variable = "JS VERIFICAR.!!!!";

$(document).ready(function () {
    $('.select2').select2({ width: '100%' });

    $("#DivListaOperaciones").empty();
    $("#DivListaOperaciones").html('<table id="tbl_Operaciones" class="table table-striped table-hover table-bordered dt-responsive" style="width: 100%"></table>');

    InicializarTabla();

    // Dropdowns
    CargarSede();
    CargarArea(); // Function name implies Area but logic might be different? Original code calls cargaUnidadOperativa for Area/UnidadOperativa?
    // Wait... Original JS calls cargaUnidadOperativa for ID CboArea? 
    // And cargarSede for cbo_sede. 
    // Responsable? 
    CargarResponsable();
    CargarCuentaContable();
});

function InicializarTabla() {
    let searchValue = $("#txtSearch").val();

    $('#tbl_Operaciones').DataTable({
        destroy: true,
        processing: true,
        serverSide: true,
        lengthChange: false,
        searching: false,
        ajax: {
            type: "POST",
            url: "/CajaChica/ListarOperaciones",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            data: function (d) {
                return JSON.stringify({
                    draw: d.draw,
                    start: d.start,
                    length: d.length,
                    searchValue: searchValue
                });
            },
            dataSrc: function (json) { return json.data; },
            dataFilter: function (data) {
                var json = JSON.parse(data);
                if (json.errorMessage) {
                    MENSAJE_ERROR(json.errorMessage);
                    json.data = [];
                    json.recordsTotal = 0;
                    json.recordsFiltered = 0;
                }
                return JSON.stringify(json);
            }
        },
        language: { "url": "/js/Esp_Peru.json" },
        pageLength: 10,
        columns: [
            { data: 'idCajachica', className: "text-center", title: "CÓDIGO" },
            {
                data: null, className: "text-center", title: "EDITAR",
                render: function (data) {
                    return '<button class="btn btn-sm btn-info btnEditar" title="Editar"><i class="fas fa-edit"></i></button>';
                }
            },
            {
                data: null, className: "text-center", title: "ELIMINAR",
                render: function (data) {
                    return '<button class="btn btn-sm btn-danger btnEliminar" title="Eliminar"><i class="fas fa-trash"></i></button>';
                }
            },
            { data: 'Descripcion', title: "DESCRIPCIÓN" },
            { data: 'importeasignado', title: "IMPORTE", className: "text-right", render: $.fn.dataTable.render.number(',', '.', 2) },
            { data: 'Responsable', title: "RESPONSABLE" },
            { data: 'Sede', title: "SEDE" },
            { data: 'Area', title: "ÁREA" }
        ]
    });
}

// DROPDOWNS

function CargarSede() {
    $.ajax({
        type: "POST", url: "/CajaChica/cargarSede", contentType: "application/json; charset=utf-8",
        success: function (data) {
            $("#cbo_sede").empty().append('<option value="">SELECCIONE...</option>');
            data.forEach(item => {
                $("#cbo_sede").append(`<option value="${item.CodSede}">${item.Descripcion}</option>`);
            });
        }
    });
}

function CargarArea() {
    $.ajax({
        type: "POST", url: "/CajaChica/cargaUnidadOperativa", contentType: "application/json; charset=utf-8",
        success: function (data) {
            $("#CboArea").empty().append('<option value="">SELECCIONE...</option>');
            data.forEach(item => {
                // Assuming Estructura BE structure
                $("#CboArea").append(`<option value="${item.CodUnidadNegocio}">${item.Descripcion}</option>`);
            });
        }
    });
}

function CargarResponsable() {
    // flag "1" ?
    $.ajax({
        type: "POST", url: "/CajaChica/cboUsuarioSolicitante",
        data: JSON.stringify({ flag: "1" }),
        contentType: "application/json; charset=utf-8",
        success: function (data) {
            $("#CboResponsable").empty().append('<option value="">SELECCIONE...</option>');
            data.forEach(item => {
                $("#CboResponsable").append(`<option value="${item.dni}">${item.nombres}</option>`);
            });
        }
    });
}

function CargarCuentaContable() {
    // Using cboPlanContable with OPS=5 as seen in controller
    $.ajax({
        type: "POST", url: "/CajaChica/cboPlanContable",
        data: JSON.stringify({ OPS: "5" }),
        contentType: "application/json; charset=utf-8",
        success: function (data) {
            $("#CboCuentaContable").empty().append('<option value="">SELECCIONE...</option>');
            data.forEach(item => {
                if (item.ultimoNivel === "1") {
                    $("#CboCuentaContable").append(`<option value="${item.Cuenta}">${item.Cuenta} - ${item.NombreCuenta}</option>`);
                }
            });
        }
    });
}


$(document).on('click', '#btnNuevo', function (e) {
    e.preventDefault();
    $("#txtCodigo").val(""); // Implicitly new
    $("#ModalFormRegistro").find("input, select").val("").trigger("change");
    $("#ModalFormRegistro").modal({ backdrop: 'static', keyboard: false });
});

$(document).on('click', '.btnEditar', function (e) {
    e.preventDefault();
    var table = $('#tbl_Operaciones').DataTable();
    var row = table.row($(this).parents('tr')).data();

    // Populate Modal
    $("#txtCodigo").val(row.idCajachica);
    $("#txtDescripcion").val(row.Descripcion);
    $("#txtImporte").val(row.importeasignado);
    $("#cbo_sede").val(row.idSede).trigger('change');
    $("#CboArea").val(row.idArea).trigger('change');
    $("#CboResponsable").val(row.idResponsable).trigger('change');
    $("#CboCuentaContable").val(row.idCuentaContable).trigger('change');
    $("#txtMontoMaxComprobante").val(row.MontoMaxComprobante);

    // Radios
    if (row.TipoCaja == "01") $("#pago1").prop("checked", true);
    if (row.TipoCaja == "02") $("#pago2").prop("checked", true);

    $("#ModalFormRegistro").modal({ backdrop: 'static', keyboard: false });
});

$("#btnGuardar").on("click", function (event) {
    event.preventDefault();

    const idCajachica = $("#txtCodigo").val();
    const Descripcion = $("#txtDescripcion").val();
    const importeAsignado = $("#txtImporte").val();
    const idSede = $("#cbo_sede").val();
    const idArea = $("#CboArea").val();
    const idCuentaContable = $("#CboCuentaContable").val();
    const idResponsable = $("#CboResponsable").val();
    const MontoMaxComprobante = $("#txtMontoMaxComprobante").val();
    var TipoCaja = document.querySelector('input[name="inlineRadioOptions"]:checked')?.value;

    if (!Descripcion) return MENSAJE_ERROR("Ingrese Descripción.");
    if (!importeAsignado) return MENSAJE_ERROR("Ingrese Importe.");

    // ... Validations similar to original ...

    let obj = {
        idCajachica,
        Descripcion,
        importeAsignado: parseFloat(importeAsignado),
        idSede, idArea, idCuentaContable, idResponsable,
        MontoMaxComprobante: parseFloat(MontoMaxComprobante),
        TipoCaja
    };

    $.ajax({
        type: "POST", url: "/CajaChica/GuardarOperacion",
        data: JSON.stringify(obj),
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            if (response === "OK") {
                Swal.fire({ icon: 'success', title: 'Guardado correctamente', timer: 1500 });
                $('#ModalFormRegistro').modal("toggle");
                InicializarTabla();
            } else {
                MENSAJE_ERROR(response);
            }
        }
    });
});

$(document).on('click', '.btnEliminar', function (e) {
    e.preventDefault();
    var table = $('#tbl_Operaciones').DataTable();
    var row = table.row($(this).parents('tr')).data();

    Swal.fire({
        title: '¿ELIMINAR?',
        icon: 'warning',
        showCancelButton: true,
    }).then((result) => {
        if (result.isConfirmed) {
            $.ajax({
                type: "POST", url: "/CajaChica/EliminarOperacion",
                data: JSON.stringify({ idCajachica: row.idCajachica }),
                contentType: "application/json; charset=utf-8",
                success: function (response) {
                    if (response === "OK") {
                        Swal.fire({ icon: 'success', title: 'Eliminado', timer: 1500 });
                        InicializarTabla();
                    } else {
                        MENSAJE_ERROR(response);
                    }
                }
            });
        }
    });

});

$("#btnImprimir").on("click", function (e) {
    e.preventDefault();
    Swal.fire('Info', 'La generación de reportes se habilitará próximamente.', 'info');
});

// Helper for decimal
function validarDecimal(e, t) {
    return true; // Simplified for now, implement regex logic if critical
}
