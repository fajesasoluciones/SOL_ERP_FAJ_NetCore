var Variable = "JS VERIFICAR.!!!!";

$(document).ready(function () {
    $('.select2').select2({ width: '100%' });
    $("#DivListaUnidadMedida").empty();
    $("#DivListaUnidadMedida").html('<table id="tbl_UnidadMedida" class="table table-striped table-hover table-bordered dt-responsive" style="width: 100%"></table>');

    InicializarTablaUnidadMedida();
    ListarUnidadMedidaSunat();
});

async function ListarUnidadMedidaSunat() {
    var PARAM = JSON.stringify({ flag: "1" });
    $.ajax({
        type: "POST",
        url: "/Logistica/ListarUnidadMedidaSunat",
        data: PARAM,
        contentType: 'application/json; charset=utf-8',
        success: function (data) {
            $('#cboCodSunat').empty();
            $("#cboCodSunat").append('<option value="">SELECCIONAR..</option>');

            for (var i = 0; i < data.length; i++) {
                addItem(data[i]);
            }
            function addItem(obj) {
                $("#cboCodSunat").append(
                    '<option value="' + obj.CodSunat + '">' + obj.CodSunat + " - " + obj.Descripcion + '</option>'
                );
            }
        },
        error: function (xhr) { console.error(xhr); }
    });
}

$("#btnConsultar").on("click", function (e) {
    e.preventDefault();
    InicializarTablaUnidadMedida();
});

$(document).on('click', '#btnNuevo', function (e) {
    e.preventDefault();
    $('#lblTitulo').html('<h4 class="modal-title">REGISTRAR UNIDAD MEDIDA</h4>');
    $("#txtCodUnidadMedida").val("");
    $("#txtDescripcion").val("");
    $("#cboCodSunat").val("").trigger("change");

    $("#nuevoUnidadMedida").modal({ backdrop: 'static', keyboard: false });
});

$("#btnGuardar").on("click", function (event) {
    event.preventDefault();

    let CodUnidadMedida = $("#txtCodUnidadMedida").val();
    let CodSunat = $("#cboCodSunat").val();
    let Descripcion = $("#txtDescripcion").val();

    if (!CodSunat) {
        MENSAJE_ERROR("Seleccione Código Sunat.");
        return false;
    }
    else if (!Descripcion) {
        MENSAJE_ERROR("Ingrese Descripción.");
        return false;
    }
    else {
        Swal.fire({
            title: '',
            text: "¿ESTÁ SEGURO DE GUARDAR UNIDAD MEDIDA?",
            icon: 'warning',
            showCancelButton: true,
            confirmButtonColor: '#3085d6',
            cancelButtonColor: '#d33',
            confirmButtonText: "Guardar",
            cancelButtonText: "Cancelar"
        }).then((result) => {
            if (result.isConfirmed) {
                GuadarUnidadMedida(CodUnidadMedida, CodSunat, Descripcion);
            }
        });
    }
});

function GuadarUnidadMedida(CodUnidadMedida, CodSunat, Descripcion) {
    var obj = JSON.stringify({
        CodUnidadMedida: CodUnidadMedida,
        CodSunat: CodSunat,
        Descripcion: Descripcion,
        flag: CodUnidadMedida === "" ? "1" : "2"
    });
    $.ajax({
        type: "POST",
        url: "/Logistica/GuadarUnidadMedida",
        data: obj,
        dataType: "json",
        contentType: 'application/json; charset=utf-8',
        error: function (xhr, ajaxOptions, thrownError) {
            MENSAJE_ERROR(xhr.status + " \n" + xhr.responseText, "\n" + thrownError);
        },
        success: function (Valor) {
            // ASPX returned result.Mensaje in d. Here assumed Valor is just the string.
            // But if we returned Json(result.Mensaje), then Valor IS the string.
            if (Valor == 'OK') {
                Swal.fire({
                    position: 'top-end',
                    icon: 'success',
                    title: 'REGISTRO GUARDADO.',
                    showConfirmButton: false,
                    timer: 1500
                });
                InicializarTablaUnidadMedida();
                $('#nuevoUnidadMedida').modal("toggle");
            } else {
                MENSAJE_ERROR("ERROR : " + Valor);
            }
        }
    });
}

function InicializarTablaUnidadMedida() {
    let Descripcion = $("#txtBuscaUnidadMedida").val();

    $('#tbl_UnidadMedida').DataTable({
        destroy: true,
        processing: true,
        serverSide: true,
        lengthChange: false,
        searching: false,
        ajax: {
            type: "POST",
            url: "/Logistica/ListarUnidadMedida",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            data: function (d) {
                return JSON.stringify({
                    draw: d.draw,
                    start: d.start,
                    length: d.length,
                    Descripcion: Descripcion
                });
            },
            dataSrc: function (json) {
                return json.data;
            },
            dataFilter: function (data) {
                var json = JSON.parse(data);
                var response = json; // Removed .d

                if (response.errorMessage) {
                    MENSAJE_ERROR("ERROR : " + response.errorMessage);
                    response.data = [];
                    response.recordsTotal = 0;
                    response.recordsFiltered = 0;
                }

                var fixedData = {
                    draw: response.draw,
                    recordsTotal: response.recordsTotal,
                    recordsFiltered: response.recordsFiltered,
                    data: response.data
                };
                return JSON.stringify(fixedData);
            }
        },
        language: { "url": "/js/Esp_Peru.json" },
        pageLength: 10,
        columns: [
            { data: 'CodUnidadMedida', className: "text-center", title: "N°" },
            {
                data: null, className: "text-center", title: "",
                render: function (data, type, row) {
                    return '<button class="btn btn-sm btn-info btnEditarUnidadMedida" title="Editar"><i class="fas fa-edit"></i></button>';
                }
            },
            {
                data: null, className: "text-center", title: "",
                render: function (data, type, row) {
                    return '<button class="btn btn-sm btn-danger btnEliminarUnidadMedida" title="Eliminar"><i class="fas fa-trash"></i></button>';
                }
            },
            { data: 'CodSunat', className: "text-center", title: "COD. SUNAT" },
            { data: 'Descripcion', title: "DESCRIPCIÓN" }
        ]
    });
}

$(document).on('click', '.btnEditarUnidadMedida', function (e) {
    e.preventDefault();

    var table = $('#tbl_UnidadMedida').DataTable();
    var row_data = table.row($(this).parents('tr')).data();

    $("#txtCodUnidadMedida").val(row_data.CodUnidadMedida);
    $("#txtDescripcion").val(row_data.Descripcion);
    $("#cboCodSunat").val(row_data.CodSunat).trigger('change');

    $("#nuevoUnidadMedida").modal({ backdrop: 'static', keyboard: false });
    $('#lblTitulo').html('<h4 class="modal-title">EDITAR UNIDAD MEDIDA</h4>');
});

$(document).on('click', '.btnEliminarUnidadMedida', function (e) {
    e.preventDefault();
    var table = $('#tbl_UnidadMedida').DataTable();
    var row_data = table.row($(this).parents('tr')).data();

    Swal.fire({
        title: '',
        text: "¿ESTÁ SEGURO DE ELIMINAR ESTE REGISTRO.?",
        icon: 'warning',
        showCancelButton: true,
        confirmButtonColor: '#3085d6',
        cancelButtonColor: '#d33',
        confirmButtonText: 'Eliminar',
        cancelButtonText: "Cancelar"
    }).then((result) => {
        if (result.isConfirmed) {
            var obj = JSON.stringify({
                CodUnidadMedida: row_data.CodUnidadMedida
            });
            $.ajax({
                type: "POST",
                url: "/Logistica/EliminarUnidadMedida",
                data: obj,
                dataType: "json",
                contentType: 'application/json; charset=utf-8',
                success: function (Valor) {
                    if (Valor == 'OK') {
                        Swal.fire({
                            position: 'top-end',
                            icon: 'success',
                            title: 'REGISTRO ELIMINADO.',
                            showConfirmButton: false,
                            timer: 1500
                        });
                        InicializarTablaUnidadMedida();
                    } else {
                        Swal.fire({ icon: 'error', title: 'ERROR', text: Valor });
                    }
                }
            });
        }
    });
});
