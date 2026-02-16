function MENSAJE_ERROR(MENSAJE) {
    Swal.fire({
        icon: 'error',
        text: MENSAJE,
        confirmButtonText: 'CERRAR'
    });
}

function obtenerValorParametro(sParametroNombre) {
    var sPaginaURL = window.location.search.substring(1);
    var sURLVariables = sPaginaURL.split('&');
    for (var i = 0; i < sURLVariables.length; i++) {
        var sParametro = sURLVariables[i].split('=');
        if (sParametro[0] == sParametroNombre) {
            return sParametro[1];
        }
    }
    return null;
}

function obtenerTextoDeBadge(html) {
    const div = document.createElement("div");
    div.innerHTML = html;
    return div.textContent.trim().toUpperCase(); // devuelve "SI" o "NO"
}

function validarPegado(event) {
    const pastedData = (event.clipboardData || window.clipboardData).getData('text');
    // Permitir solo si contiene números, coma o punto
    return /^[0-9.,]+$/.test(pastedData);
}

function validarValor(input) {
    // Reemplaza todo lo que no sea número, coma o punto
    input.value = input.value.replace(/[^0-9.,]/g, '');
}

function ValidarCargaImagen(inputId) {
    var input = document.getElementById(inputId);
    var file = input.files[0];
    var filePath = file.name;
    var fileSizeMB = file.size / (1024 * 1024); // Convertir a MB

    // Validar extensión
    var allowedExtensions = /(\.jpg|\.jpeg|\.png)$/i;
    if (!allowedExtensions.exec(filePath)) {
        Swal.fire({
            icon: 'error',
            text: 'SOLO SE PERMITEN IMÁGENES EN FORMATO JPG/JPEG/PNG',
            confirmButtonText: 'CERRAR'
        });
        input.value = '';
        document.getElementById("imgPreview").style.display = "none";
        return false;
    }

    // Validar tamaño
    if (fileSizeMB > 5) {
        Swal.fire({
            icon: 'error',
            text: 'ARCHIVO DEMASIADO GRANDE. MÁXIMO PERMITIDO: 5 MB',
            confirmButtonText: 'CERRAR'
        });
        input.value = '';
        document.getElementById("imgPreview").style.display = "none";
        return false;
    }

    // Vista previa
    var reader = new FileReader();
    reader.onload = function (e) {
        var preview = document.getElementById("imgPreview");
        preview.src = e.target.result;
        preview.style.display = "block";
    };
    reader.readAsDataURL(file);

    return true;
}

function validarDecimal(event, input) {
    const charCode = event.which ? event.which : event.keyCode;

    // Permitir números (0-9)
    if (charCode >= 48 && charCode <= 57) return true;

    // Permitir solo un punto (.) y que no esté al inicio
    if (charCode === 46) {
        if (input.value.includes('.') || input.selectionStart === 0) {
            return false;
        }
        return true;
    }

    // Bloquear todo lo demás
    return false;
}
function getSafeValue(selector) {
    const element = $(selector);
    // Si el elemento no existe en el DOM, devolvemos cadena vacía.
    if (element.length === 0) {
        return "";
    }
    // Devolvemos el valor o una cadena vacía si es null/undefined.
    return element.val() || "";
}


/**
* Aplica validación numérica a campos de texto (solo números o con decimales).
* Si el usuario intenta ingresar caracteres inválidos, se muestra un efecto visual.
* 
* @param {string} selector - Selector jQuery de los inputs (ejemplo: "#txtPrecio, #txtCantidad").
* @param {boolean} permitirDecimal - true para permitir decimales, false solo números enteros.
*/
function aplicarValidacionNumerica(selector, permitirDecimal = true) {
    $(document).on("input", selector, function () {
        let valorAnterior = this.value;
        let nuevoValor = valorAnterior;

        if (permitirDecimal) {
            // Permitir números y un punto decimal
            nuevoValor = nuevoValor.replace(/[^0-9.]/g, '');
            // Evitar múltiples puntos
            if ((nuevoValor.match(/\./g) || []).length > 1) {
                nuevoValor = nuevoValor.replace(/\.+$/, "");
            }
        } else {
            // Solo números enteros
            nuevoValor = nuevoValor.replace(/[^0-9]/g, '');
        }

        if (valorAnterior !== nuevoValor) {
            this.value = nuevoValor;
            mostrarAdvertenciaCampo(this);
        }
    });
}

/**
 * Resalta un campo con borde rojo temporal para indicar un ingreso inválido.
 * @param {HTMLElement} input - El control que tuvo ingreso inválido.
 */
function mostrarAdvertenciaCampo(input) {
    const $campo = $(input);

    if (!$campo.hasClass("input-invalido")) {
        $campo.addClass("input-invalido");

        // Remover el estilo después de 700 ms
        setTimeout(() => {
            $campo.removeClass("input-invalido");
        }, 700);
    }
}

function convertirFechaAFormatoInput(fecha) {
    if (!fecha) return "";
    const partes = fecha.split("/");
    if (partes.length === 3) {
        return `${partes[2]}-${partes[1].padStart(2, '0')}-${partes[0].padStart(2, '0')}`;
    }
    return fecha;
}

function ValidarCargaPDF(inputId) {
    var input = document.getElementById(inputId);
    var previewFrame = document.getElementById("pdfPreviewFrame");
    var placeholder = document.getElementById("pdfPlaceholder");

    // --- Configuración ---
    var maxFileSizeMB = 10; 
    var allowedExtensions = /(\.pdf)$/i; 
    // ---------------------

    // 1. Limpiar estado inicial
    previewFrame.style.display = "none";
    previewFrame.src = "";
    placeholder.style.display = "block";
    placeholder.textContent = "Seleccione un archivo PDF para previsualizar.";

    if (input.files.length === 0) {
        return false;
    }

    var file = input.files[0];
    var filePath = file.name;
    var fileSizeMB = file.size / (1024 * 1024);

    // 2. Validar Extensión
    if (!allowedExtensions.exec(filePath)) {
        Swal.fire({
            icon: 'error',
            text: 'SOLO SE PERMITEN ARCHIVOS EN FORMATO PDF (.pdf)',
            confirmButtonText: 'CERRAR'
        });
        input.value = '';
        return false;
    }

    // 3. Validar Tamaño
    if (fileSizeMB > maxFileSizeMB) {
        Swal.fire({
            icon: 'error',
            text: 'ARCHIVO DEMASIADO GRANDE. MÁXIMO PERMITIDO: ' + maxFileSizeMB + ' MB',
            confirmButtonText: 'CERRAR'
        });
        input.value = '';
        return false;
    }

    // 4. Generar Previsualización (Solo si pasa las validaciones)
    var reader = new FileReader();
    placeholder.textContent = "Cargando previsualización local...";

    reader.onload = function (e) {
        previewFrame.src = e.target.result;
        previewFrame.style.display = "block"; // Mostrar el iframe
        placeholder.style.display = "none";  // Ocultar el mensaje

        setTimeout(() => {
        }, 500);
    };

    reader.onerror = function (e) {
        Swal.fire({
            icon: 'error',
            text: 'Error al leer el archivo PDF. Intente de nuevo.',
            confirmButtonText: 'CERRAR'
        });
        placeholder.textContent = "Error al cargar la previsualización.";
        input.value = '';
        return false;
    };

    reader.readAsDataURL(file);

    return true;
}

// ----------------------------------------------------------------------------------
// Lógica para actualizar el texto del label del input de archivo y llamar a la validación
// ----------------------------------------------------------------------------------
document.addEventListener('DOMContentLoaded', function () {
    const fileInput = document.getElementById('filePDF');
    if (fileInput) {
        fileInput.addEventListener('change', function (e) {
            var fileName = e.target.files[0] ? e.target.files[0].name : 'Seleccione Contrato';
            var label = document.querySelector('label[for="filePDF"]');
            if (label) {
                label.textContent = fileName;
            }
            ValidarCargaPDF('filePDF');
        });
    }
});