var datatable;
$(document).ready(function () {
    loadDataTable();
})
function loadDataTable() {
    datatable = $('#tbldata').DataTable(
        {
            "ajax": {
                "url": "/Admin/Category/GetAll"
            },
            "columns": [
                { "data": "name", "width": "70%" },
                {
                    "data": "id",
                    "render": function (data) {
                        return `
<div class=text-center>
<a href="/Admin/Category/upsert/${data}" class="btn btn-success">
<i class="fas fa-edit"></i>
</a>
<a class="btn btn-danger" onclick=Delete("/Admin/Category/Delete/${data}")>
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
    