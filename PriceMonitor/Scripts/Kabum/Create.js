$(document).ready(function () {
    $('#allNotifications').change(function () {
        if ($(this).is(':checked')) $('#onlyDiscount').prop('checked', false);
    });

    $('#onlyDiscount').change(function () {
        if ($(this).is(':checked')) $('#allNotifications').prop('checked', false);
    });

    const $form = $('#insertProductForm');

    $('#saveProduct').click(function (e) {
        e.preventDefault();

        const data = {
            supplierName: $('#supplierSelect').val(),
            productUrl: $('#productUrl').val(),
            updateFrequency: $('#updateFrequency').val(),
            contactInfo: $('#contactInfo').val(),
            allNotifications: $('#allNotifications').is(':checked')
        };

        console.log(data);

        $.ajax({
            url: 'InsertNewProduct',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify(data),
            success: function (data) {

                console.log(data);

                if (data.success) {
                    Swal.fire({
                        icon: 'success',
                        title: 'Success!',
                        text: 'Product saved successfully!',
                        confirmButtonColor: '#3085d6',
                        confirmButtonText: 'OK'
                    }).then(() => $form[0].reset());
                } else {
                    let message = 'Error saving product. Please try again!';

                    if (data.message && data.message.trim() !== '') {
                        message = data.message;
                    }

                    Swal.fire({
                        icon: 'error',
                        title: 'Oops...',
                        text: message,
                        confirmButtonColor: '#d33',
                        confirmButtonText: 'OK'
                    });
                }    
            },
            error: function () {
                Swal.fire({
                    icon: 'error',
                    title: 'Oops...',
                    text: 'Error saving product. Please try again!',
                    confirmButtonColor: '#d33',
                    confirmButtonText: 'OK'
                });
            }
        });
    });
});
