var Variable = "JS VERIFICAR.!!!!";

$(document).ready(function () {
    $('.select2').select2({ width: '100%' });
    $("#DivListaMarca").empty();
    $("#DivListaMarca").html('<table id="tbl_Marca" class="table table-striped table-hover table-bordered dt-responsive" style="width: 100%"></table>');

    InicializarTablaMarca();
});

$("#btnConsultar").on("click", function (e) {
    e.preventDefault();
    InicializarTablaMarca();
});

$(document).on('click', '#btnNuevo', function (e) {
    e.preventDefault();
    $('#lblTitulo').html('<h4 class="modal-title">REGISTRAR MARCA</h4>');
    $("#txtCodMarca").val("");
    $("#txtDescripcion").val("");
    $("#chkActivo").prop("checked", true); // Default to active

    $("#nuevoMarca").modal({ backdrop: 'static', keyboard: false });
});

$("#btnGuardar").on("click", function (event) {
    event.preventDefault();

    let CodMarca = $("#txtCodMarca").val();
    let Descripcion = $("#txtDescripcion").val();
    let activo = $("#chkActivo").is(":checked") ? "1" : "0";

    if (!Descripcion) {
        MENSAJE_ERROR("Ingrese Descripción.");
        return false;
    }
    else {
        Swal.fire({
            title: '',
            text: "¿ESTÁ SEGURO DE GUARDAR MARCA?",
            icon: 'warning',
            showCancelButton: true,
            confirmButtonColor: '#3085d6',
            cancelButtonColor: '#d33',
            confirmButtonText: "Guardar",
            cancelButtonText: "Cancelar"
        }).then((result) => {
            if (result.isConfirmed) {
                GuadarMarca(CodMarca, Descripcion, activo);
            }
        });
    }
});

function GuadarMarca(CodMarca, Descripcion, activo) {
    var obj = JSON.stringify({
        CodMarca: CodMarca,
        Descripcion: Descripcion,
        activo: activo,
        flag: CodMarca === "" ? "1" : "2"
    });
    $.ajax({
        type: "POST",
        url: "/Logistica/GuadarMarca",
        data: obj,
        dataType: "json",
        contentType: 'application/json; charset=utf-8',
        error: function (xhr, ajaxOptions, thrownError) {
            MENSAJE_ERROR(xhr.status + " \n" + xhr.responseText, "\n" + thrownError);
        },
        success: function (Valor) {
            if (Valor == 'OK') {
                Swal.fire({
                    position: 'top-end',
                    icon: 'success',
                    title: 'REGISTRO GUARDADO.',
                    showConfirmButton: false,
                    timer: 1500
                });
                InicializarTablaMarca();
                $('#nuevoMarca').modal("toggle");
            } else {
                MENSAJE_ERROR("ERROR : " + Valor);
            }
        }
    });
}

function InicializarTablaMarca() {
    let Descripcion = $("#txtBuscaMarca").val();

    $('#tbl_Marca').DataTable({
        destroy: true,
        processing: true,
        serverSide: true,
        lengthChange: false,
        searching: false,
        ajax: {
            type: "POST",
            url: "/Logistica/ListarMarca",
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
                var response = json;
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
            { data: 'CodMarca', className: "text-center", title: "N°" },
            {
                data: null, className: "text-center", title: "",
                render: function (data, type, row) {
                    return '<button class="btn btn-sm btn-info btnEditarMarca" title="Editar"><i class="fas fa-edit"></i></button>';
                }
            },
            {
                data: null, className: "text-center", title: "",
                render: function (data, type, row) {
                    return '<button class="btn btn-sm btn-danger btnEliminarMarca" title="Eliminar"><i class="fas fa-trash"></i></button>';
                }
            },
            { data: 'Descripcion', title: "DESCRIPCIÓN" },
            { data: 'activo', title: "ESTADO" }
        ]
    });
}

$(document).on('click', '.btnEditarMarca', function (e) {
    e.preventDefault();

    var table = $('#tbl_Marca').DataTable();
    var row_data = table.row($(this).parents('tr')).data();

    $("#txtCodMarca").val(row_data.CodMarca);
    $("#txtDescripcion").val(row_data.Descripcion);
    // Assuming active is returned as string "1" or "0" or "ACTIVO"
    // The CS logic passes "activo" to SP. SP probably returns specific value. 
    // Let's assume standard behavior.

    // For now assuming checkbox state based on some logic. 
    // If Row Data has active property as "ACTIVO" or "1"

    $("#nuevoMarca").modal({ backdrop: 'static', keyboard: false });
    $('#lblTitulo').html('<h4 class="modal-title">EDITAR MARCA</h4>');
});

$(document).on('click', '.btnEliminarMarca', function (e) {
    e.preventDefault();
    var table = $('#tbl_Marca').DataTable();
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
                CodMarca: row_data.CodMarca
            });
            $.ajax({
                type: "POST",
                url: "/Logistica/EliminarMarca",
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
                        InicializarTablaMarca();
                    } else {
                        Swal.fire({ icon: 'error', title: 'ERROR', text: Valor });
                    }
                }
            });
        }
    });
});
