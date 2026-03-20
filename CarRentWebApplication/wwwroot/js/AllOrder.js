//var datatable;
//$(document).ready(function () {
//    loadDataTable();

//});
//function loadDataTable() {
//    datatable = $('#tbldata').DataTable({
//        "ajax": {
//            "url": "/Customer/AllOrder/GetAll"
//        },
//        "columns": [
//            { "data": "applicationUser.name" },
//            { "data": "name" },
//            { "data": "licence" },
//            { "data": "car.name" },
//            { "data": "startTime" },
//            { "data": "endTime" },
//            { "data": "appovel" },
//            { "data": "paymentId" },
//            { "data": "totalPrice" },
//            {
//                "data": "id",
//                "render": function (data, type, row) {

//                    // call createcheckoutbutton function passing the row object
//                    //return createcheckoutbutton(row, data);
//                    return `<button class="payment-button btn btn-info" data-id="${data}">Pay Now</button>`
//                }


//            }


//        ]
//    });
//}

////function createCheckoutButton(row) {
////    var stripe = Stripe('@ViewBag.StripePublicKey');

////    var amountInCents = row.totalPrice * 100; // Convert totalPrice to cents

////    var checkoutButton = document.createElement('button');
////    checkoutButton.className = 'stripe-button';
////    checkoutButton.setAttribute('data-amount', amountInCents);
////    checkoutButton.setAttribute('data-name', 'CarRent');
////    checkoutButton.setAttribute('data-description', 'Invoice Payment');
////    checkoutButton.setAttribute('data-image', 'https://stripe.com/img/documentation/checkout/marketplace.png');
////    checkoutButton.setAttribute('data-locale', 'auto');
////    checkoutButton.setAttribute('data-currency', 'usd');

////    checkoutButton.addEventListener('click', function () {
////        // When the button is clicked, redirect to Checkout
////        stripe.redirectToCheckout({
////            lineItems: [{ price: 'price_1JQBF12eZvKYlo2Ct0oB0d8j', quantity: 1 }],
////            mode: 'payment',
////            successUrl: 'https://yourwebsite.com/success',
////            cancelUrl: 'https://yourwebsite.com/cancel',
////        }).then(function (result) {
////            if (result.error) {
////                // If there's an error, display it to the user
////                console.error(result.error.message);
////            }
////        });
////    });

////    return checkoutButton;
////}
//// Add click event listener for payment buttons
//$('#tbldata').on('click', '.payment-button', function () {
//    var row = datatable.row($(this).parents('tr')).data();
//    createCheckoutButton(row);
//});


//function createCheckoutButton(row) {
//    var stripe = Stripe('@ViewBag.StripePublicKey');
//    var amountInCents = row.totalPrice * 100; // Convert totalPrice to cents

//    // Redirect to Checkout when button is clicked
//    stripe.redirectToCheckout({
//        lineItems: [{ price: 'price_1JQBF12eZvKYlo2Ct0oB0d8j', quantity: 1 }],
//        mode: 'payment',
//        successUrl: 'https://yourwebsite.com/success',
//        cancelUrl: 'https://yourwebsite.com/cancel',
//    }).then(function (result) {
//        if (result.error) {
//            // If there's an error, display it to the user
//            console.error(result.error.message);
//        }
//    });
//}
document.addEventListener("DOMContentLoaded", function () {
    loadDataTable();
});

function loadDataTable() {
    // Load DataTable with AJAX data
    datatable = $('#tbldata').DataTable({
        "ajax": {
            "url": "/Customer/AllOrder/GetAll"
        },
        "columns": [
            { "data": "applicationUser.name" },
                        { "data": "name" },
                        { "data": "licence" },
                        { "data": "car.name" },
                        { "data": "startTime" },
                        { "data": "endTime" },
                        { "data": "appovel" },
                        { "data": "paymentId" },
                        { "data": "totalPrice" },
            // Your column definitions...
            {
                "data": "id",
                "render": function (data, type, row) {
                    // Call createCheckoutButton function passing the row object
                    return createCheckoutButton(row,data);
                   
                                       return `<button class="payment-button btn btn-info" data-id="${data}">Pay Now</button>`
                }
            }
        ]
    });
}

function createCheckoutButton(row) {
    var stripe = Stripe('@ViewBag.StripePublicKey');

    if (!stripe) {
        console.error('Stripe object is not defined.');
        return null;
    }

    var amountInCents = row.totalPrice * 100; // Convert totalPrice to cents

    var checkoutButton = document.createElement('button');
    checkoutButton.className = 'stripe-button';
    checkoutButton.setAttribute('data-amount', amountInCents);
    checkoutButton.setAttribute('data-name', 'CarRent');
    checkoutButton.setAttribute('data-description', 'Invoice Payment');
    checkoutButton.setAttribute('data-image', 'https://stripe.com/img/documentation/checkout/marketplace.png');
    checkoutButton.setAttribute('data-locale', 'auto');
    checkoutButton.setAttribute('data-currency', 'usd');

    checkoutButton.addEventListener('click', function () {
        // When the button is clicked, redirect to Checkout
        stripe.redirectToCheckout({
            lineItems: [{ price: 'price_1JQBF12eZvKYlo2Ct0oB0d8j', quantity: 1 }],
            mode: 'payment',
            successUrl: 'https://yourwebsite.com/success',
            cancelUrl: 'https://yourwebsite.com/cancel',
        }).then(function (result) {
            if (result.error) {
                // If there's an error, display it to the user
                console.error(result.error.message);
            }
        });
    });

    return checkoutButton;
}
