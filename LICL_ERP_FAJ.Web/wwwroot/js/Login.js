
var Titulo_Mensajes = "ERP - ACTIVA 511 - Fajesa ";

function pAlertHtml(tipo, mensaje, ruta) {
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
    } else if (eval(tipo) == 2) {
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
        title: Titulo_Mensajes,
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

function ConfirmOperacion(sender, message) {
    if ($(sender).attr("confirmed") == "true") { return true; }

    ConfigConfirm(message, function (confirmed) {
        if (confirmed) {
            $(sender).attr('confirmed', confirmed);
            sender.click();
        }
    });

    return false;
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
