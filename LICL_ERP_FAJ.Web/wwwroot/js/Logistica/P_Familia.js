var Variable = "JS VERIFICAR.!!!!";

$(document).ready(function () {
    $('.select2').select2({ width: '100%' });

    // Configurar Select2 AJAX para cuentas contables
    $('.select2ajax').select2({
        width: '100%',
        ajax: {
            url: "/Logistica/cboPlanContableAjax",
            dataType: 'json',
            delay: 250,
            type: "POST",
            contentType: "application/json; charset=utf-8",
            data: function (params) {
                return JSON.stringify({
                    OPS: '3', // As seen in JS
                    search: params.term
                });
            },
            processResults: function (data) {
                return {
                    results: data.results
                };
            }
        },
        placeholder: 'Seleccione Cuenta',
        minimumInputLength: 1
    });

    $("#DivListaFamilia").empty();
    $("#DivListaFamilia").html('<table id="tbl_Familia" class="table table-striped table-hover table-bordered dt-responsive" style="width: 100%"></table>');

    InicializarTablaFamilia();
    CargarSubGenerica();

    // Shared Dropdowns initialization for modal
    cargarComboPlanContable("3", 'cboCuentaSuministrosCompra');
    cargarComboPlanContable("3", 'cboCuentaMercaderiasVentas');
    cargarComboPlanContable("3", 'cboCuentaProvision');
    cargarComboPlanContable("3", 'cboCuentaSuministrosConsumo');
    cargarComboPlanContable("3", 'dboCuentaOrdenDebe');
    cargarComboPlanContable("3", 'cboCuentaOrdenHaber');

    // Extra dynamic ones
    cargarComboPlanContable("3", 'cboCuentaTransitoSuministros');
    cargarComboPlanContable("3", 'cboCuentaRev');
    cargarComboPlanContable("3", 'cboCuentaEna');
    cargarComboPlanContable("3", 'cboCuentaRevEna');
    cargarComboPlanContable("3", 'cboCuentaEntEna');
    cargarComboPlanContable("3", 'cboCuentaEntRevEna');
    cargarComboPlanContable("3", 'cboTransitoActivos');
});

function InicializarTablaFamilia() {
    let Descripcion = $("#txtBuscaFamilia").val();
    let Especifica = "";

    $('#tbl_Familia').DataTable({
        destroy: true,
        processing: true,
        serverSide: true,
        lengthChange: false,
        searching: false,
        ajax: {
            type: "POST",
            url: "/Logistica/ListarMaestroFamilia",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            data: function (d) {
                return JSON.stringify({
                    draw: d.draw,
                    start: d.start,
                    length: d.length,
                    Descripcion: Descripcion,
                    Especifica: Especifica
                });
            },
            dataSrc: function (json) { return json.data; },
            dataFilter: function (data) {
                var json = JSON.parse(data);
                var response = json;
                if (response.errorMessage) {
                    MENSAJE_ERROR("ERROR : " + response.errorMessage);
                    response.data = [];
                    response.recordsTotal = 0;
                    response.recordsFiltered = 0;
                }
                return JSON.stringify({
                    draw: response.draw,
                    recordsTotal: response.recordsTotal,
                    recordsFiltered: response.recordsFiltered,
                    data: response.data
                });
            }
        },
        language: { "url": "/js/Esp_Peru.json" },
        pageLength: 10,
        columns: [
            { data: 'CodFamilia', className: "text-center", title: "CÓDIGO" },
            {
                data: null, className: "text-center", title: "",
                render: function (data, type, row) {
                    return '<button class="btn btn-sm btn-info btnEditarFamilia" title="Editar"><i class="fas fa-edit"></i></button>';
                }
            },
            {
                data: null, className: "text-center", title: "",
                render: function (data, type, row) {
                    return '<button class="btn btn-sm btn-danger btnEliminarFamilia" title="Eliminar"><i class="fas fa-trash"></i></button>';
                }
            },
            { data: 'Descripcion', title: "FAMILIA" },
            { data: 'SubGenerica_BE.subgenerica', title: "SUBGENÉRICA" },
            { data: 'Especifica_BE.descripcion', title: "ESPECÍFICA" },
            { data: 'CuentaGastos', title: "CUENTA" }
        ]
    });
}

$("#btnConsultar").on("click", function (e) {
    e.preventDefault();
    InicializarTablaFamilia();
});

$(document).on('click', '#btnNuevo', function (e) {
    e.preventDefault();
    $('#lblTitulo').html('<h4 class="modal-title">REGISTRAR FAMILIA</h4>');
    $("#nuevoFamilia").find("input, select").val("").trigger("change");
    $("#chk_activo").prop("checked", true);

    // Reset Dynamic Sections
    $("#divSoloSuministros20201").addClass("d-none");
    $("#divSoloActivos206").addClass("d-none");

    $("#nuevoFamilia").modal({ backdrop: 'static', keyboard: false });
});

// Dropdowns Logic
async function CargarSubGenerica() {
    var PARAM = JSON.stringify({ flag: "1" });
    $.ajax({
        type: "POST",
        url: "/Logistica/ListarSubGenerica",
        data: PARAM,
        contentType: 'application/json; charset=utf-8',
        success: function (data) {
            $('#cboSubGenerica').empty().append('<option value="">SELECCIONAR..</option>');
            for (var i = 0; i < data.length; i++) {
                $("#cboSubGenerica").append('<option value="' + data[i].subgenerica + '">' + data[i].subgenerica + ' - ' + data[i].descripcion + '</option>');
            }
        }
    });
}

$("#cboSubGenerica").on("change", function () {
    let subgenerica = $(this).val();
    $("#cbo_especifica").empty().append('<option value="">SELECCIONAR..</option>');

    if (subgenerica) {
        var PARAM = JSON.stringify({ flag: "1", subgenerica: subgenerica });
        $.ajax({
            type: "POST",
            url: "/Logistica/ListarEspecificaFamilia",
            data: PARAM, // Fixed typo
            contentType: 'application/json; charset=utf-8',
            success: function (data) {
                for (var i = 0; i < data.length; i++) {
                    $("#cbo_especifica").append('<option value="' + data[i].especifica + '">' + data[i].especifica + ' - ' + data[i].descripcion + '</option>');
                }
            }
        });

        // Dynamic Visibility Logic
        if (subgenerica === '20201') {
            $("#divSoloSuministros20201").removeClass("d-none");
            $("#divSoloActivos206").addClass("d-none");
        } else if (subgenerica === '20601' || subgenerica === '20602') {
            $("#divSoloSuministros20201").addClass("d-none");
            $("#divSoloActivos206").removeClass("d-none");
        } else {
            $("#divSoloSuministros20201").addClass("d-none");
            $("#divSoloActivos206").addClass("d-none");
        }
    }
});

async function cargarComboPlanContable(OPS, comboId) {
    // We can pre-load these or rely on select2ajax. 
    // The original code used preload heavily. We will use preload for standard combos.
    var PARAM = JSON.stringify({ OPS: OPS });
    $.ajax({
        type: "POST",
        url: "/Logistica/cboPlanContableFamilia", // Shared Action
        data: PARAM,
        contentType: 'application/json; charset=utf-8',
        success: function (data) {
            const $combo = $('#' + comboId);
            $combo.empty().append('<option value="">SELECCIONE...</option>');
            data.forEach(item => {
                // Check if ultimoNivel logic applies
                let disabled = item.ultimoNivel != "1";
                if (!disabled) {
                    $combo.append(`<option value="${item.Cuenta}">${item.Cuenta} - ${item.NombreCuenta}</option>`);
                }
            });
        }
    });
}

$("#btnGuardar").on("click", function (event) {
    event.preventDefault();
    let SubGenerica = $("#cboSubGenerica").val();
    let especifica = $("#cbo_especifica").val();
    let CodFamilia = $("#txtCodFamilia").val(); // If editing
    let Descripcion = $("#txt_descripcion").val();

    // Mapping fields
    let parmcCuentaCompra = $("#cboCuentaSuministrosCompra").val();
    let parmcCuentaGastosVentas = $("#cboCuentaMercaderiasVentas").val();
    let parmCuentaProv = $("#cboCuentaProvision").val();
    let parmCuentaConsumo = $("#cboCuentaSuministrosConsumo").val();
    let parmcCuentaOrdenDebe = $("#dboCuentaOrdenDebe").val();
    let parmcCuentaOrdenHaber = $("#cboCuentaOrdenHaber").val();

    // Logic from Add.js
    let parmcCuentaTranSumi = (SubGenerica == '20201' ? $("#cboCuentaTransitoSuministros").val() : '');

    let isActivo = (SubGenerica === '20601' || SubGenerica === '20602');
    let parmcCuentaRev = (isActivo ? $("#cboCuentaRev").val() : '');
    let parmcCuentaEna = (isActivo ? $("#cboCuentaEna").val() : '');
    let parmcCuentaRevEna = (isActivo ? $("#cboCuentaRevEna").val() : '');
    let parmcCuentaEntEna = (isActivo ? $("#cboCuentaEntEna").val() : '');
    let parmcCuentaEntRevEna = (isActivo ? $("#cboCuentaEntRevEna").val() : '');
    let parmcCuentaTranActi = (isActivo ? $("#cboTransitoActivos").val() : '');
    let parmDepreciacionAnual = (isActivo ? $("#txt_depreciacionAnual").val() : 0);
    let parmDepreciacionAnualRevaluacion = (isActivo ? $("#txt_depreciacionAnualRevaluacion").val() : 0);

    let activo = $("#chk_activo").is(":checked") ? "1" : "0";

    if (!SubGenerica) { MENSAJE_ERROR("Seleccione SubGenérica."); return; }
    if (!especifica) { MENSAJE_ERROR("Seleccione Específica."); return; }
    if (!Descripcion) { MENSAJE_ERROR("Ingrese Descripción."); return; }

    Swal.fire({
        title: '', text: "¿ESTÁ SEGURO DE GUARDAR FAMILIA?", icon: 'warning',
        showCancelButton: true, confirmButtonText: "Guardar", cancelButtonText: "Cancelar"
    }).then((result) => {
        if (result.isConfirmed) {
            let obj = {
                especifica, CodFamilia, Descripcion,
                CuentaGastos: parmcCuentaCompra,
                CuentaGastosVentas: parmcCuentaGastosVentas,
                CuentaProvision: parmCuentaProv,
                CuentaConsumo: parmCuentaConsumo,
                CuentaOrdenDebe: parmcCuentaOrdenDebe,
                CuentaOrdenHaber: parmcCuentaOrdenHaber,
                CuentaTransitoSuministro: parmcCuentaTranSumi,
                CuentaRevaluacion: parmcCuentaRev,
                CuentaEnajenacion: parmcCuentaEna,
                CuentaRevalEnajenacion: parmcCuentaRevEna,
                CuentaEntregaEnajenacion: parmcCuentaEntEna,
                CuentaEntregaRevalEnajenacion: parmcCuentaEntRevEna,
                CuentaTransitoActivo: parmcCuentaTranActi,
                DepreciacionAnual: parseFloat(parmDepreciacionAnual) || 0,
                DepreciacionAnualReval: parseFloat(parmDepreciacionAnualRevaluacion) || 0,
                activo: activo,
                flag: CodFamilia ? "2" : "1"
            };

            $.ajax({
                type: "POST",
                url: "/Logistica/GrabarFamilia",
                data: JSON.stringify(obj),
                contentType: 'application/json; charset=utf-8',
                success: function (Valor) {
                    if (Valor == 'OK') {
                        Swal.fire({ icon: 'success', title: 'REGISTRO GUARDADO', timer: 1500 });
                        $('#nuevoFamilia').modal("toggle");
                        InicializarTablaFamilia();
                    } else {
                        MENSAJE_ERROR("ERROR : " + Valor);
                    }
                }
            });
        }
    });
});

$(document).on('click', '.btnEditarFamilia', function (e) {
    e.preventDefault();
    var table = $('#tbl_Familia').DataTable();
    var row_data = table.row($(this).parents('tr')).data();

    $('#lblTitulo').html('<h4 class="modal-title">EDITAR FAMILIA</h4>');
    $("#nuevoFamilia").modal({ backdrop: 'static', keyboard: false });

    // Fetch details
    var obj = JSON.stringify({ CodFamilia: row_data.CodFamilia, flag: "1" });
    $.ajax({
        type: "POST",
        url: "/Logistica/MaestroFamilia",
        data: obj,
        contentType: 'application/json; charset=utf-8',
        success: function (data) {
            if (data.Exito && data.LResults.length > 0) {
                let item = data.LResults[0];
                $("#txtCodFamilia").val(item.CodFamilia);
                $("#txt_descripcion").val(item.Descripcion);
                $("#chk_activo").prop("checked", item.activo == "1");

                // Trigger chain
                $("#cboSubGenerica").val(item.SubGenerica_BE.subgenerica).trigger('change');

                // Wait for Specs to load
                setTimeout(() => {
                    $("#cbo_especifica").val(item.Especifica_BE.especifica).trigger('change');
                }, 500);

                // Set accounts
                $("#cboCuentaSuministrosCompra").val(item.CuentaGastos).trigger('change');
                $("#cboCuentaMercaderiasVentas").val(item.CuentaGastosVentas).trigger('change');
                $("#cboCuentaProvision").val(item.CuentaProvision).trigger('change');
                $("#cboCuentaSuministrosConsumo").val(item.CuentaConsumo).trigger('change');
                $("#dboCuentaOrdenDebe").val(item.CuentaOrdenDebe).trigger('change');
                $("#cboCuentaOrdenHaber").val(item.CuentaOrdenHaber).trigger('change');

                // Dynamic
                $("#cboCuentaTransitoSuministros").val(item.CuentaTransitoSuministro).trigger('change');

                $("#cboCuentaRev").val(item.CuentaRevaluacion).trigger('change');
                $("#cboCuentaEna").val(item.CuentaEnajenacion).trigger('change');
                $("#cboCuentaRevEna").val(item.CuentaRevalEnajenacion).trigger('change');
                $("#cboCuentaEntEna").val(item.CuentaEntregaEnajenacion).trigger('change');
                $("#cboCuentaEntRevEna").val(item.CuentaEntregaRevalEnajenacion).trigger('change');
                $("#cboTransitoActivos").val(item.CuentaTransitoActivo).trigger('change');

                $("#txt_depreciacionAnual").val(item.DepreciacionAnual);
                $("#txt_depreciacionAnualRevaluacion").val(item.DepreciacionAnualReval);
            }
        }
    });
});

$(document).on('click', '.btnEliminarFamilia', function (e) {
    e.preventDefault();
    var table = $('#tbl_Familia').DataTable();
    var row_data = table.row($(this).parents('tr')).data();

    Swal.fire({
        title: '', text: "¿ESTÁ SEGURO DE ELIMINAR ESTE REGISTRO?", icon: 'warning',
        showCancelButton: true, confirmButtonText: 'Eliminar'
    }).then((result) => {
        if (result.isConfirmed) {
            $.ajax({
                type: "POST", url: "/Logistica/EliminarMaestroFamilia",
                data: JSON.stringify({ CodFamilia: row_data.CodFamilia }),
                contentType: 'application/json; charset=utf-8',
                success: function (Valor) {
                    if (Valor == 'OK') {
                        Swal.fire({ icon: 'success', title: 'ELIMINADO', timer: 1500 });
                        InicializarTablaFamilia();
                    } else {
                        MENSAJE_ERROR(Valor);
                    }
                }
            });
        }
    });
});
