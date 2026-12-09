(function () {
    let poDataTable;

    $(function () {
        poDataTable = $('#potable').DataTable({
            serverSide: true,
            processing: true,
            ajax: {
                url: '/PurchaseOrder/GetPurchaseOrders',
                type: 'GET',
                error: function (xhr) {
                    $('#poError')
                        .removeClass('d-none')
                        .text('Unable to load data (HTTP ' + xhr.status + ').');
                }
            },
            columns: [
                { data: 'podate' },
                { data: 'pono' },
                { data: 'pokey' },
                { data: 'supplierName' },
                { data: 'totalDue' },
                { data: 'remarks' },
                {
                    data: null,
                    orderable: false,
                    searchable: false,
                    render: function (data, type, row) {
                        const id = row.poId ?? row.id ?? '';
                        return '<button type="button" class="btn btn-sm btn-outline-danger" onclick="openDeleteModal(' + id + ')">Delete</button>';
                    }
                }
            ]
        });
    });

    window.refreshTable = function () {
        if (poDataTable) {
            poDataTable.ajax.reload(null, false);
        }
    };
})();

