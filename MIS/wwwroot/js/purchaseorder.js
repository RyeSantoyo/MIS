// Get the purchase order data and populate the table //
$(function () {
    $('#poTable').DataTable({
        serverSide: true,
        processing: true,

        ajax: {
            url: '/PurchaseOrder/GetPurchaseOrders',
            type: 'GET',
            error: function () {
                $('#poError')
                    .removeClass('d-none')
                    .text('Unable to load data.');
            }
        },

        columns: [
            { data: 'PoDate' },
            { data: 'Pono' },
            { data: 'poKey' },
            { data: 'supplierName' },
            { data: 'totalDue' },
            { data: 'remarks' },

        ]
    })
});
// End get po //

$(function () {


});




