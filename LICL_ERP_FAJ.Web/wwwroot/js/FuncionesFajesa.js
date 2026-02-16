//Funciones del 
var Titulo_Mensajes = "ERP - ACTIVA 511 - Fajesa ";
function AbrirReporte(Url, pparameters) {
    pparameters = (typeof pparameters == 'undefined') ? '_blank' : pparameters;
    window.open(Url, pparameters);
}
function redirect_by_post(purl, pparameters, in_new_tab) {
    pparameters = (typeof pparameters == 'undefined') ? {} : pparameters;
    in_new_tab = (typeof in_new_tab == 'undefined') ? true : in_new_tab;

    var form = document.createElement("form");
    $(form).attr("id", "reg-form").attr("name", "reg-form").attr("action", purl).attr("method", "post").attr("enctype", "multipart/form-data");
    if (in_new_tab) {
        $(form).attr("target", "_blank");
    }
    $.each(pparameters, function (key) {
        $(form).append('<input type="hidden" name="' + key + '" value="' + this + '" />');
    });
    document.body.appendChild(form);
    form.submit();
    document.body.removeChild(form);

    return false;
}


function pAlertHtml(tipo, mensaje,ruta) {
    var htmlMensaje = "";
    ruta = (typeof ruta == 'undefined') ? "" : ruta;
    switch(eval(tipo)){
        case 1 :         //Success
            htmlMensaje = '<div class="alert alert-success"><i class="fa fa-check-circle"></i> ' + mensaje + '</div>';
            break;
        case 2: // Info 
            htmlMensaje = '<div class="alert alert-info"><i class="fa fa fa-info-circle"></i> ' + mensaje + '</div>';
            break;
        case 3: // Warning
            htmlMensaje = '<div class="alert alert-warning"><i class="fa fa-warning"></i> ' + mensaje + '</div>';
            break;
        case 4: // Error
            htmlMensaje = '<div class="alert alert-danger"><i class="fa fa-times-circle"></i> ' + mensaje + '</div>';
            break;
    }
    if (ruta == "") {
        bootbox.alert({
            title: Titulo_Mensajes,
            message: htmlMensaje,
        });
    } else {
        bootbox.alert({
            title: Titulo_Mensajes,
            message: htmlMensaje,
            callback: function () {
                window.location = ruta;
            }
        });
    }
}

function MensajeCerrarPopupHtml(tipo, mensaje, IdNameModal) {
    var htmlMensaje = "";
    if (eval(tipo) == 1) {
        //Success
        htmlMensaje = '<div class="alert alert-success"><i class="fa fa-check-circle"></i> ' + mensaje + '</div>';
    } else {
        //Error
        htmlMensaje = '<div class="alert alert-danger"><i class="fa fa-times-circle"></i> ' + mensaje + '</div>';
    }
    bootbox.alert({
        title: Titulo_Mensajes,
        message: htmlMensaje,
    });
    $('#' + IdNameModal).modal('hide');
}
function GrabarHtml(tipo, mensaje, ruta) {
    var htmlMensaje = "";
    if (eval(tipo) == 1) {
        //Success
        htmlMensaje = '<div class="alert alert-success"><i class="fa fa-check-circle"></i> ' + mensaje + '</div>';
        if (ruta == "") {
            bootbox.alert({
                title: Titulo_Mensajes,
                message: htmlMensaje
            });
        } else {
            bootbox.alert({
                title: Titulo_Mensajes,
                message: htmlMensaje,
                callback: function () {
                    window.location = ruta;
                }
            });
        }
    } else if(eval(tipo) == 2){
        //Error
        htmlMensaje = '<div class="alert alert-danger"><i class="fa fa-times-circle"></i> ' + mensaje + '</div>';
        bootbox.alert({
            title: Titulo_Mensajes,
            message: htmlMensaje
        });
    }
    else if (eval(tipo) == 3) {
        //Error
        htmlMensaje = '<div class="alert alert-warning"><i class="fa fa-times-circle"></i> ' + mensaje + '</div>';
        bootbox.alert({
            title: Titulo_Mensajes,
            message: htmlMensaje
        });
    }

}
function CerrarPopupHtml(IdNameModal) {
    $('#' + IdNameModal).modal('hide');
}
function AbrirPopupHtml(IdNameModal) {
    $('#' + IdNameModal).modal('show');
}

var ConfigConfirm = function (message, callback) {
    var options = {
        title:Titulo_Mensajes,
        message: message
    };
    options.buttons = {
        cancel: {
            label: "No",
            className: "btn-default",
            callback: function (result) {
                callback(false);
            }
        },
        main: {
            label: "Yes",
            className: "btn-primary",
            callback: function (result) {
                callback(true);
            }
        }
    };
    bootbox.dialog(options);
};

function DeleteConfirm(sender) {
    if ($(sender).attr("confirmed") == "true") { return true; }

    ConfigConfirm("¿Estás seguro de eliminar el registro?", function (confirmed) {
        if (confirmed) {
            $(sender).attr('confirmed', confirmed);
            sender.click();
        }
    });

    return false;
}




function ConfirmOperacion(sender,message) {
    if ($(sender).attr("confirmed") == "true") { return true; }

    ConfigConfirm(message, function (confirmed) {
        if (confirmed) {
            $(sender).attr('confirmed', confirmed);
            sender.click();
        }
    });

    return false;
}

function daTableSimpleAcademus(Control, nivel) {
    var tabla = $(Control).DataTable({
        "destroy": true,
        select: true,
        "language": {
            url: nivel + "static/js/localizacion/es_ES.json",
            emptyTable: "No hay registros disponibles"
        },
        responsive: true,
        "sPaginationType": "full_numbers",
        stateSave: true,
    });
}
function daTableRowIndex2(Control,nivel) {
    var tabla = $(Control).DataTable({
        "destroy":true,
        "language": {
            url: nivel + "static/js/localizacion/es_ES.json",
            emptyTable: "No hay registros disponibles"
        },
        responsive: true,
        "sPaginationType": "full_numbers",
        stateSave: true,
    });
    tabla.on('order.dt search.dt', function () {
        tabla.column(0, { search: 'applied', order: 'applied' }).nodes().each(function (cell, i) {
            cell.innerHTML = i + 1;
        });
    }).draw();
}
function daTableRowIndex(Control,Nivel) {

    var tabla = $(Control).DataTable({
        "destroy": true,
        select:true,
        "language": {
            url: Nivel + "static/js/localizacion/es_ES.json",
            emptyTable: "No hay registros disponibles"
        },
        responsive: true,
        "sPaginationType": "full_numbers",
        stateSave: true,
    });
    tabla.on('order.dt search.dt', function () {
        tabla.column(0, { search: 'applied', order: 'applied' }).nodes().each(function (cell, i) {
            cell.innerHTML = i + 1;
        });
    }).draw();
   

}
function dtSimpleAcaRowIndex2(Control, nivel) {
    var tabla = $(Control).DataTable({
        "destroy": true,
        select: true,
        "paging": false,
        "filter": false,
        "info": false,
        "language": {
            url: nivel + "static/js/localizacion/es_ES.json",
            emptyTable: "No hay registros disponibles"
        },
        responsive: true,
        "sPaginationType": "full_numbers",
        stateSave: true,
    })
    tabla.on('order.dt search.dt', function () {
        tabla.column(0, { search: 'applied', order: 'applied' }).nodes().each(function (cell, i) {
            cell.innerHTML = i + 1;
        });
    }).draw();
}

//function setDatePicker() {
//    $('.fechaSIRC').datepicker({
//        autoclose:true,
//        format: "dd/mm/yyyy",
//        zIndexOffset: '9999999',
//        onSelect: function() {}
//    });
//    $('.group_fechaSIRC').datepicker({
//        pickTime: false,
//        pickDate: true,
//        autoclose: true,
//        format: "dd/mm/yyyy",
//        zIndexOffset: '9999999'
//    });

//    $('.fechaSIGA2').datepicker({
//        autoclose: true,
//        format: "dd/mm/yyyy",
//        zIndexOffset: '9999999',
//        onSelect: function () {
//            this.fireEvent && this.fireEvent('onchange') || $(this).change();
//        }
//    }).datepicker('setDate', 'today');
//    $('.FechaInicio').datepicker({
//        pickTime: false,
//        pickDate: true,
//        autoclose: true,
//        format: "mm/yyyy",
//        startView: "year",
//        minViewMode: "months",
//        zIndexOffset: '9999999',
//        onSelect: function () {
//            this.fireEvent && this.fireEvent('onchange') || $(this).change();
//        }
//    });
//}

function returnHomePage(ruta) {
   // window.location = ruta;
    document.location.href = "/main/P_MenuPrincipal001.aspx";
}

$(document).ready(function () {
    if (Sys != null) {
        Sys.Application.add_load(AppLoad);
    }
    daTableSimpleAcademus("#Gvd_Listado");
    //setDatePicker();
    
   /* $('li[data-toggle="collapse"]').each(function () {
        if ($(this).next('ul').length == 0) {
            $(this).removeAttr('data-toggle').removeAttr('data-target').removeClass('collapsed');
            //$(this).find('span.arrow').remove();
        }
    });
    $('ul#menu > ul').on('show.bs.collapse', function (e, obj) {
        
        $("ul#menu-content > ul").not(this).removeClass("in");
        var currentHead = $(this).prev("li");
        $("ul#menu-content > li").not(currentHead).removeClass("active");
        $(currentHead).addClass("active");
    });*/

});


function AppLoad() {
    var prm = Sys.WebForms.PageRequestManager.getInstance();
    if (prm!=null) {
        prm.add_endRequest(EndRequestHandler);
    }
    function EndRequestHandler(sender, args) {
        if (sender._postBackSettings.panelsToUpdate != null) {
            daTableSimpleAcademus("#Gvd_Listado");
            //setDatePicker();
        }

    }
}



function pAlertHtml2(tipo, mensaje, ruta) {
    var htmlMensaje = "";
    ruta = (typeof ruta == 'undefined') ? "" : ruta;
    switch (eval(tipo)) {
        case 1:         //Success
            htmlMensaje = '<div class="alert alert-success"><i class="fa fa-check-circle"></i> ' + mensaje + '</div>';
            break;
        case 2: // Info 
            htmlMensaje = '<div class="alert alert-info"><i class="fa fa fa-info-circle"></i> ' + mensaje + '</div>';
            break;
        case 3: // Warning
            htmlMensaje = '<div class="alert alert-warning"><i class="fa fa-warning"></i> ' + mensaje + '</div>';
            break;
        case 4: // Error
            htmlMensaje = '<div class="alert alert-danger"><i class="fa fa-times-circle"></i> ' + mensaje + '</div>';
            break;
    }
    if (ruta == "") {
        bootbox.alert({
            title: "Mensaje de sistema",
            message: htmlMensaje,
        });
    } else {
        bootbox.alert({
            title: "Mensaje de sistema",
            message: htmlMensaje,
            callback: function () {
                window.location = ruta;
            }
        });
    }
}
/*GetDate - Format dd/mm/yyyy*/
function fGetDateddMMyyyy() {
    let date = new Date()

    let day = date.getDate()
    let month = date.getMonth() + 1
    let year = date.getFullYear()

    var str_Fecha = '';
    if (month < 10) {
        str_Fecha = `${day}-0${month}-${year}`;
    } else {
        str_Fecha = `${day}-${month}-${year}`;
    }
    return str_Fecha;
}

/* Devuelve el color RGB en formato [0,0,0]*/
function ConvertToRGB(value) {
    if (value === undefined || value === '' || value === "transparent")
        value = [255, 255, 255];
    else if (value.indexOf("rgb") > -1)
        value = value.replace(/[^\d,]/g, '').split(',').map(function (x) { return parseInt(x) });
    else if (value.indexOf("#") > -1)
        value = value.replace(/^#?([a-f\d])([a-f\d])([a-f\d])$/i
                         , function (m, r, g, b) { return '#' + r + r + g + g + b + b })
                .substring(1).match(/.{2}/g)
                .map(function (x) { return parseInt(x, 16) });
    else if (Array.isArray(value))
        return value;
    else {
        var canvas, context;
        canvas = document.createElement('canvas');
        canvas.height = 1;
        canvas.width = 1;
        context = canvas.getContext('2d');
        context.fillStyle = 'rgba(0, 0, 0, 0)';
        // We're reusing the canvas, so fill it with something predictable
        context.clearRect(0, 0, 1, 1);
        context.fillStyle = value;
        context.fillRect(0, 0, 1, 1);
        var imgData = context.getImageData(0, 0, 1, 1);
        value = imgData.data.slice
        ? imgData.data.slice(0, 3)
        : [imgData.data[0], imgData.data[1], imgData.data[2]];
    }
    return value;
}