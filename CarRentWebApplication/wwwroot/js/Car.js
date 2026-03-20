var datatable;
$(document).ready(function () {
    loadDataTable();
})
function loadDataTable() {
    datatable = $('#tbldata').DataTable(
        {
            "ajax": {
                "url": "/Admin/Car/GetAll"
            },
            "columns": [
                { "data": "name", "width": "10%" },
                { "data": "discription", "width": "20%" },
                { "data": "fule", "width": "10%" },
                { "data": "transmission", "width": "10%" },
                { "data": "dailyPrice", "width": "10%" },
                { "data": "weekPrice", "width": "10%" },
                { "data": "category.name", "width": "10%" },
                { "data": "brand.name", "width": "10%" },
                {
                    "data": "id",
                    "render": function (data) {
                        return `
                                <div class=text-center>
                                    <a href="/Admin/Car/upsert/${data}" class="btn btn-success">
                                        <i class="fas fa-edit"></i>
                                    </a>
                                    <a class="btn btn-danger" onclick=Delete("/Admin/Car/Delete/${data}")>
                                        <i class="fas fa-trash-alt"></i>
                                    </a>
                                </div>
                                `;
                    }
                }
            ]
        })
}
function Delete(url) {
    swal({
        title: "want to delete data?",
        icon: "warning",
        buttons: true,
        dangerModel: true,
    }).then((willDelete) => {
        if (willDelete) {
            $.ajax({
                url: url,
                type: "Delete",
                success: function (data) {
                    if (data.success) {
                        datatable.ajax.reload();
                        toastr.success(data.message);
                    }
                    else {
                        toastr.error(data.message);
                    }
                }

            })
        }
    })
}
