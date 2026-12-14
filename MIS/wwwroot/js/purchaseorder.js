(function () {
    let poDataTable;
    getSuppliers();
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
                {
                    data: 'podate',
                    render: function (data, type, row) {
                        if (!data) return '';

                        // Keep raw ISO string for sorting and filtering
                        if (type === 'sort' || type === 'type') {
                            return data;
                        }

                        const date = new Date(data);
                        if (isNaN(date.getTime())) return data;

                        const month = String(date.getMonth() + 1).padStart(2, '0');
                        const day = String(date.getDate()).padStart(2, '0');
                        const year = date.getFullYear();

                        return `${month}-${day}-${year}`; // e.g., 12-14-2026
                    }
                },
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

    function getSuppliers() {
        $.ajax({
            url: '/Supplier/GetSuppliers',
            type: 'GET',
            data: {
                draw: 1,
                start: 0,
                length: 1000
            },
            success: function (response) {
                const list = response && Array.isArray(response.data) ? response.data : [];
                const $supplierSelect = $('#SupplierId');

                $supplierSelect.empty().append('<option value="">-- Select Supplier --</option>');

                list.forEach(function (supplier) {
                    const address = supplier.officeAddress ? ` (${supplier.officeAddress})` : '';
                    const text = `${supplier.supplierName}${address}`;
                    $supplierSelect.append(
                        $('<option>', {
                            value: supplier.supplierId,
                            text: text
                        })
                    );
                });
            },
            error: function (xhr) {
                $('#poError')
                    .removeClass('d-none')
                    .text('Unable to load suppliers (HTTP ' + xhr.status + ').');
            }
        });
    }

    $(function () {
        $('#createPoModal').on('show.bs.modal', function () {
            getSuppliers();
        });
    });




})();// end of jQuery closure