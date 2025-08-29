$(document).ready(function () {
    $("#ddlEstado").change(function () {
        $("#ddlMunicipio").empty();
        $.ajax({
            type: 'GET',
            url: 'MunicipioGetByIdEstado',
            dataType: 'json',
            data: { IdEstado: $("#ddlEstado").val() },
            success: function (municipios) {
                $("#ddlEstado").append('<option value="0">' + 'Seleccione un Municipio' + '</option>'); // Agregar nueva opcion a dropdownlist
                $.each(municipios.Objects, function (i, municipio) { // iteramos los valores con foreach
                    $("#ddlMunicipio").append('<option value="'  // agregar las opciones que tengamos
                        + municipio.IdMunicipio + '">'
                        + municipio.Nombre + '</option>');
                });
            },
            error: function (ex) {
                alert('Failed.' + ex);
            }
        });
    });

    $("#ddlMunicipio").change(function () {
        $("ddlColonia").empty();
        $.ajax({
            type: 'GET',
            url: 'ColoniaGetByIdMunicipio',
            dataType: 'json',
            data: { IdMunicipio: $("#ddlMunicipio").val() },
            success: function (colonias) {
                $("#ddlMunicipio").append('<option value="0">' + 'Seleccione una Colonia' + '</option>');
                $.each(colonias.Objects, function (i, colonia) {
                    $("#ddlColonia").append('<option value="'
                        + colonia.IdColonia + '">'
                        + colonia.Nombre + '</option>');
                })
            }
        })
    })
});
