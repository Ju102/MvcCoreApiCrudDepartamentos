let url = "https://apicorecruddepartamentosjor.azurewebsites.net/";

function convertDeptToJSON(id, nombre, localidad) {
    let dept = new Object();
    dept.idDepartamento = id;
    dept.nombre = nombre;
    dept.localidad = localidad;

    var json = JSON.stringify(dept);
    return json;
}

function getDepartamentosAsync(callBack) {
    let request = "api/departamentos";

    $.ajax({
        url: url + request,
        type: "GET",
        dataType: "json",
        success: function (data) {
            console.log("Leyendo departamentos...");
            callBack(data);
        }
    });
}

function createDepartamentoAsync(id, nombre, localidad, callBack) {
    var json = convertDeptToJSON(id, nombre, localidad);

    let request = "api/departamentos";
    $.ajax({
        url: url + request,
        type: "POST",
        data: json,
        contentType: "application/json",
        success: function (data) {
            console.log("Departamento insertado con exito.");
            callBack();
        }
    });
}

function updateDepartamentoAsync(id, nombre, localidad, callBack) {
    var json = convertDeptToJSON(id, nombre, localidad);

    let request = "api/departamentos";
    $.ajax({
        url: url + request,
        type: "PUT",
        data: json,
        contentType: "application/json",
        success: function (data) {
            console.log("Departamento insertado con exito.");
            callBack();
        }
    });
}

function deleteDepartamentoAsync(id, callBack) {
    let request = "api/departamentos/" + id;
    $.ajax({
        url: url + request,
        type: "DELETE",
        success: function (data) {
            console.log("Departamento eliminado con exito.");
            callBack();
        }
    });
}