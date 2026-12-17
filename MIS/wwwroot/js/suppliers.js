//Get Suppliers
$(function () {
    let supTable;

        $('#suppliersTable').DataTable({
            serverSide: true,
            processing: true,
            ajax: {
                url: '/Supplier/GetSuppliers',
                type: 'GET',
                error: function () {
                    $('#suppliersError')
                        .removeClass('d-none')
                        .text('Unable to load data.');
                }
            },
            columns: [
                { data: 'supplierName' },
                { data: 'tradeName' },
                { data: 'officeAddress' },
                { data: 'supplierTin' },
                { data: 'officeTelNo' },
                { data: 'mobileNo' },
                { data: 'officeFaxNo' },
                { data: 'contactPerson' },
                { data: 'creditTerms' }
            ]
        })
    });
    
    
