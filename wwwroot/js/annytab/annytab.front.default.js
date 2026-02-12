// Run when all javascript has been loaded
window.addEventListener('load', function(event) {

    // Get main menu
    let menu = document.querySelector('nav.main-menu');

    // Hide and show menu
    document.addEventListener('mouseover', function(event) {

        if(window.innerWidth < 1280) {
            
            // Show all dropdowns
            let dropdowns = document.querySelectorAll('nav.main-menu .drop-down');
            dropdowns.forEach(el => {
                el.style.display = 'block';
            });
            return;
        }

        // Get menu
        let parent = event.target.classList.contains('menu') ? event.target : event.target.closest('.menu');
        let child = event.target.classList.contains('drop-down') ? event.target : event.target.closest('.drop-down');
        
        if(parent) {

            // Hide all other dropdowns
            let dropdowns = document.querySelectorAll('nav.main-menu .drop-down');
            dropdowns.forEach(el => {
                el.style.display = 'none';
            });

            // Get drop-down menu
            let dropdown = menu.querySelector('ul[data-parent="' + parent.getAttribute('id') + '"].drop-down');

            // Show drop-down menu
            if(dropdown && isVisible(dropdown) === false) {
                
                dropdown.style.display = 'block';
            }
        }
        else if (!parent && !child) {
           
            // Hide all dropdowns
            let dropdowns = document.querySelectorAll('nav.main-menu .drop-down');
            dropdowns.forEach(el => {
                el.style.display = 'none';
            });
        }

    }, false);

    // Enable buttons
    enableButtons();

}, false);

// Toggle menu
function toggleMenu(ctrl) {

    // Get the element
    let el = document.querySelector('nav.main-menu');
    let icon = ctrl.children[0];

    // Alter menu
    if(icon.classList.contains('fa-bars')) {
        ctrl.setAttribute('aria-expanded', 'true');
        ctrl.setAttribute('aria-label', 'Stäng meny');
        icon.classList.remove('fa-bars');
        icon.classList.add('fa-xmark');
        el.style.maxHeight = '100vh';
    }
    else {
        ctrl.setAttribute('aria-expanded', 'false');
        ctrl.setAttribute('aria-label', 'Öppna meny');
        icon.classList.remove('fa-xmark');
        icon.classList.add('fa-bars');
        el.style.maxHeight = '0';
    }
    
} // End of the toggleMenu method

// Toggle search form
function toggleSearch(ctrl) {

    // Get the element
    let el = document.querySelector('form.search');
    let icon = ctrl.children[0];
    
    // Alter search box
    if(icon.classList.contains('fa-magnifying-glass')) {
        ctrl.setAttribute('aria-expanded', 'true');
        ctrl.setAttribute('aria-label', 'Stäng sökformulär');
        icon.classList.remove('fa-magnifying-glass');
        icon.classList.add('fa-xmark');
        el.style.maxHeight = '100%';
        el.style.borderBottom = '1px solid #999';
    }
    else {
        ctrl.setAttribute('aria-expanded', 'false');
        ctrl.setAttribute('aria-label', 'Öppna sökformulär');
        icon.classList.remove('fa-xmark');
        icon.classList.add('fa-magnifying-glass');
        el.style.maxHeight = '0';
        el.style.borderBottom = '0';
    }

} // End of the toggleSearch method

// Toggle show text
function toggleShowText() {

    // Get elements
    let summary = document.querySelector('.summary');
    let text = summary.querySelector('.text');
    let overlay = summary.querySelector('.overlay');
    let panel = summary.querySelector('.panel');
    let button = summary.querySelector('.button');

    // Toggle text
    if(text.offsetHeight < 99) {
        overlay.style.display = 'none';
        panel.style.display = 'none';
    }
    else if(text.classList.contains('hide')) {
        text.classList.remove('hide');
        overlay.style.display = 'none';
        button.innerHTML = '<i class="fa-solid fa-chevron-up fa-fw"></i> Visa mindre';
    }
    else {
        text.classList.add('hide');
        overlay.style.display = 'block';
        button.innerHTML = '<i class="fa-solid fa-chevron-down fa-fw"></i> Visa mer';
    }

} // End of the toggleShowText method

// Update product information
function updateProduct() {

    // Get elements
    let product_code = document.querySelector('input[name="ProductCode"]');
    let manufacturer_code = document.querySelector('input[name="ManufacturerCode"]');
    let product_price = document.querySelector('input[name="ProductPrice"]');
    let ordinary_price = document.querySelector('input[name="OrdinaryPrice"]');
    let display_code = document.querySelector('.product-code');
    let display_price = document.querySelector('.product-price');
    let product_weight = document.querySelector('input[name="ProductWeight"]');
    let display_weight = document.querySelector('.product-weight');
    let product_gtin = document.querySelector('input[name="ProductGtin"]');
    let display_gtin = document.querySelector('.product-gtin');
    let product_quantity = document.querySelector('input[name="Quantity"]');
    let display_stock_status = document.querySelector('.stock-status');
    let variant_image = document.querySelector('input[name="VariantImage"]');
    let display_image = document.querySelector('#main-image');
    let out_of_stock_status = document.querySelector('input[name="OutOfStockStatus"]');
    let add_to_cart_button = document.querySelector('#add-to-cart-button');
    let stock_status = document.querySelector('input[name="ProductStockStatus"]');

    // Get values
    let vat_factor = parseFloat(document.querySelector('input[name="VatFactor"]').value);
    let discount_factor = parseFloat(document.querySelector('input[name="DiscountFactor"]').value);
    let unit_code = document.querySelector('input[name="ProductUnitCode"]').value;

    // Set intial values
    let code = product_code.getAttribute('data-code');
    let mpn = manufacturer_code.value;
    let gtin = product_gtin.value;
    let price = parseFloat(product_price.value);
    let weight = parseFloat(product_weight.value);
    let image = variant_image.value;
    let stock_status_html = stock_status.value;
    
    // Get all select boxes
    let select = document.querySelectorAll('form select');
    for(var i = 0; i < select.length; i++) {
        let option = select[i].options[select[i].selectedIndex];
        code = code + option.getAttribute('data-code');
    }

    // Get stock data
    let variant_data = document.querySelector('#variant-data').querySelector('#' + code);
    if(variant_data !== null) {

        // Enable button
        add_to_cart_button.removeAttribute('disabled');

        let level = parseFloat(variant_data.querySelector('.VariantQuantityInStock').innerHTML);
        mpn = variant_data.querySelector('.VariantManufacturerCode').innerHTML;
        gtin = variant_data.querySelector('.VariantGtin').innerHTML;
        price = parseFloat(variant_data.querySelector('.VariantUnitPrice').innerHTML);
        weight = parseFloat(variant_data.querySelector('.VariantWeightInGram').innerHTML);
        image = variant_data.querySelector('.VariantImage').innerHTML;
        
        // Display stock level
        if(level > parseFloat(0)) {
            let level_string = level > parseFloat(100) ? "100+ " + unit_code : level.toLocaleString("sv-SE", {maximumFractionDigits: 2}) + " " + unit_code;
            stock_status_html = '<i class="fa-solid fa-circle-check fa-fw" style="color: green;"></i> Finns i lager (' + level_string + ')';
        }
        else {
            switch (out_of_stock_status.value) {
                case "Out Of Stock":
                    stock_status_html = '<i class="fa-solid fa-circle-xmark fa-fw" style="color: red;"></i> Ej i lager';
                    break;
                case "2 - 3 Days":
                    stock_status_html = '<i class="fa-solid fa-circle-info fa-fw" style="color: #2980B9;"></i> 2 till 3 dagar';
                    break;
                case "In Stock":
                    stock_status_html = '<i class="fa-solid fa-circle-check fa-fw" style="color: green;"></i> I lager';
                    break;
                case "Made To Order":
                    stock_status_html = '<i class="fa-solid fa-circle-info fa-fw" style="color: #2980B9;"></i> Beställningsvara';
                    break;
                case "Pre-Order":
                    stock_status_html = '<i class="fa-solid fa-circle-info fa-fw" style="color: #2980B9;"></i> Förhandsbeställning';
                    break;
                default:
                    stock_status_html = '<i class="fa-solid fa-circle-xmark fa-fw" style="color: red;"></i> Ej i lager';
                    break;
            }
        }

        // Restrict ordering
        if(out_of_stock_status.value === 'Out Of Stock') {
            product_quantity.setAttribute('max', level.toFixed(2));
            if(level <= parseFloat(0)) {
                add_to_cart_button.setAttribute('disabled', true);
            } 
        }

        // Display and save gtin
        if (gtin !== null && gtin !== "") {
            product_gtin.value = gtin;
            display_gtin.innerHTML = gtin;
        }

        // Display and weight
        if (weight !== null && weight !== "") {
            product_weight.value = weight.toFixed(2);
            display_weight.innerHTML = weight.toLocaleString("sv-SE", {maximumFractionDigits: 2}) + ' gram';
        }

        // Display variant image
        if (image !== null && image !== "") {
            variant_image.value = image;
            display_image.setAttribute('src', '/upload/product/' + variant_image.value);
            display_image.setAttribute('data-lightbox-href', '/upload/product/' + variant_image.value);
        }
        else {
            variant_image.value = variant_image.getAttribute('data-src');
            display_image.setAttribute('src', '/upload/product/' + variant_image.value);
            display_image.setAttribute('data-lightbox-href', '/upload/product/' + variant_image.value);
        }

        // Display the price
        if(discount_factor < 1.00) {
            document.querySelector('.ordinary-price').innerHTML = "(" + (price * vat_factor).toLocaleString("sv-SE", {maximumFractionDigits: 2}) + " SEK)";
        }
        product_code.value = code;
        manufacturer_code.value = mpn;
        display_code.innerHTML = code;
        product_price.value = (price * discount_factor * vat_factor).toFixed(2);
        ordinary_price.value = (price * 1.00 * vat_factor).toFixed(2);
        display_price.innerHTML = (price * discount_factor * vat_factor).toLocaleString("sv-SE", {maximumFractionDigits: 2}) + " SEK";
        display_stock_status.innerHTML = stock_status_html;
        stock_status.value = stock_status_html;
    }

} // End of the updateProduct method

// Post form data
async function postForm(url, form, successCallback, errorCallback, validate = true) {

    // Disable buttons
    disableButtons();

    // Check if the form is valid
    if (validate && await annytab.validation.valid(form) === false) { enableButtons(); return false; }

    // Get form data
    var fd = new FormData(form);

    // Post form data
    var xhr = new XMLHttpRequest();
    xhr.open('POST', url, true);
    xhr.onload = function () {
        
        // Cehck if the response is successfull
        if (xhr.status === 200) {

            // Get the response
            var data = JSON.parse(xhr.response);

            // Callback success
            successCallback(data);

            // Enable buttons
            enableButtons();
        }
        else
        {
            // Callback error information
            data = { success: false, message: xhr.status + " - " + xhr.statusText };
            if (errorCallback !== null) { errorCallback(data); enableButtons(); }
        }
    };
    xhr.onerror = function ()
    {
        // Callback error information
        data = { success: false, message: xhr.status + " - " + xhr.statusText };
        if (errorCallback !== null) { errorCallback(data); enableButtons(); }
    };
    xhr.send(fd);

} // End of the postForm method

// Post form data
async function postFormData(url, formData, successCallback, errorCallback) {

    // Disable buttons
    disableButtons();

    // Post form data
    var xhr = new XMLHttpRequest();
    xhr.open('POST', url, true);
    xhr.onload = function () {
        
        // Cehck if the response is successfull
        if (xhr.status === 200) {

            // Get the response
            var data = JSON.parse(xhr.response);

            // Callback success
            successCallback(data);

            // Enable buttons
            enableButtons();
        }
        else
        {
            // Callback error information
            data = { success: false, message: xhr.status + " - " + xhr.statusText };
            if (errorCallback !== null) { errorCallback(data); enableButtons(); }
        }
    };
    xhr.onerror = function ()
    {
        // Callback error information
        data = { success: false, message: xhr.status + " - " + xhr.statusText };
        if (errorCallback !== null) { errorCallback(data); enableButtons(); }
    };
    xhr.send(formData);

} // End of the postFormData method

// Submit a form with recaptcha
async function submitFormWithRecaptcha(url, selector = '#inputForm') {

    grecaptcha.ready(function() {
        grecaptcha.execute('6LcmlHcmAAAAAEiiz50044GXhAPphwvmXuxzpowO', {action: 'submit'}).then(function(token) {
            document.querySelector(selector).insertAdjacentHTML('beforeend', '<input type="hidden" name="g-recaptcha-response" value="' + token + '" />');
            submitForm(url, selector);
        });
      });

} // End of the submitFormWithRecaptcha method

// Submit a form
async function submitForm(url, selector = '#inputForm') {
    
    // Disable buttons
    disableButtons();

    // Get the form
    var form = document.querySelector(selector);

    if(url === '/kund/glomt-losenord') {
        form.querySelector('input[name="password"').value = "secret";
    }

    // Make sure that the form is valid
    if (await annytab.validation.valid(form) === false) { enableButtons(); return false; }

    // Get form data
    var fd = new FormData(form);

    // Post form data
    var xhr = new XMLHttpRequest();
    xhr.open('POST', url, true);
    xhr.onload = function ()
    {
        if (xhr.status === 200)
        {
            // Get the response
            var data = JSON.parse(xhr.response);

            // Check the success status
            if (data.success === true)
            {
                // Check if we should redirect the user or show a message
                if (data.url !== null && data.url !== '')
                {
                    // Redirect the user
                    location.href = data.url;
                }
                else
                {
                    // Output a success message
                    annytab.notifier.show('success', data.message);
                }
            }
            else
            {
                // Output error information
                annytab.notifier.show('error', data.message);
            }
        }
        else
        {
            // Output error information
            annytab.notifier.show('error', xhr.status + " - " + xhr.statusText);
        }

        // Enable buttons
        enableButtons();
    };
    xhr.onerror = function ()
    {
        // Output error information
        annytab.notifier.show('error', xhr.status + " - " + xhr.statusText);

        // Enable buttons
        enableButtons();
    };
    xhr.send(fd);

} // End of the submitForm method

// Add to cart
async function addToCart() {

    // Post form
    await postForm('/varukorg/lagg-till', document.querySelector('#inputForm'), 
        function (data) {

            // Loop shopping cart
            let quantity = 0;

            for (var [key, value] of Object.entries(data)) {
                quantity += parseFloat(value.quantity);
            }

            document.querySelector('.quantity').innerHTML = quantity.toFixed(0);
            let input = document.querySelector('input[name="Quantity"]');

            // Output a success message
            annytab.notifier.show('success', input.value.toLocaleString("sv-SE", {maximumFractionDigits: 2}) + ' ' + document.querySelector('input[name="ProductName"]').value + ' har lagts till i <a href="/kassa">varukorgen</a>.');
        },
        function (data) {

            // Output error information
            annytab.notifier.show('error', data.message);
        });

} // End of the addToCart method

// Set cart quantity
async function setCartQuantity(product_code, quantity) {

    // Create form data
    var fd = new FormData();
    fd.append('ProductCode', product_code);
    fd.append('Quantity', quantity)

    // Post form data
    await postFormData('/varukorg/uppdatera', fd, 
        function (data) {

            // Check if we should redirect the user or show an error message
            if (data.url !== null && data.url !== '') {
                
                // Redirect the user
                location.href = data.url;
            }
            else {

                // Output a success message
                annytab.notifier.show('error', data.message);
            }
        },
        function (data) {

            // Output error information
            annytab.notifier.show('error', data.message);
        });

} // End of the setCartQuantity method

// Check if an element is visible
function isVisible(e) {
    return !!( e.offsetWidth || e.offsetHeight || e.getClientRects().length );
} // End of the isVisible method

// Disable buttons
function disableButtons() {

    var buttons = document.getElementsByClassName('btn-disablable');
    for (var i = 0; i < buttons.length; i++) {
        buttons[i].setAttribute('disabled', true);
    }

} // End of the disableButtons method

// Enable buttons
function enableButtons() {

    var buttons = document.getElementsByClassName('btn-disablable');
    for (var i = 0; i < buttons.length; i++) {
        setTimeout(function (button) { button.removeAttribute('disabled'); }, 1000, buttons[i]);
    }

} // End of the enableButtons method

// Check or uncheck all checkboxes in a list
function checkToggle(ctrl) {

    // Get all checkboxes
    let checkboxes = document.querySelectorAll('.select');

    // Loop checkboxes
    for(var i = 0; i < checkboxes.length; i++) {
        
        if(ctrl.checked === true) {
            checkboxes[i].checked = true;
        }
        else {
            checkboxes[i].checked = false;
        }
    }

} // End of the checkToggle method

// Perform an action on items in a list
function listFormAction(args) {

    // Disable buttons
    disableButtons();

    // Get all checkboxes
    let checkboxes = document.querySelectorAll('.select');
    let selection_error = document.querySelector('#selection-error').value;

    if (args[0] === 'edit') {

        // Loop checkboxes
        for(var i = 0; i < checkboxes.length; i++) {
            
            if(checkboxes[i].checked === true) {
                location.href = args[1] + checkboxes[i].getAttribute('data-id');
                return;
            }
        }

        // Output error information
        annytab.notifier.show('error', selection_error);

        // Enable buttons
        enableButtons();
    }

} // End of the listFormAction method

// Print a document
function printDocument() {

    // Disable buttons
    disableButtons();

    var printArea = document.querySelector('#printArea').getAttribute('srcdoc');
    var printWindow = window.open('', 'Order', 'top=20,left=20,width=' + (screen.width - 80) + ',height=' + (screen.height - 80));
    printWindow.document.write(printArea);
    printWindow.document.close();
    printWindow.print();

    // Enable buttons
    enableButtons();
  
} // End of the printDocument method

// Show or hide organization data
function toggleOrganizationData(ctrl) {

    if(ctrl.value === "Private Individual") {
        document.querySelector('#organization-data').style.display = 'none';
    }
    else {
        document.querySelector('#organization-data').style.display = 'block';
    }

} // End of the toggleOrganizationData method

// Toggle invoice address
function toggleInvoiceAddress () {
    if(document.querySelector('input[name="DeviatingInvoiceAddress"]').checked === false) {
        document.querySelector('#InvoiceAddress').style.display = 'none';
    }
    else {
        document.querySelector('#InvoiceAddress').style.display = 'block';
    }
} // End of the toggleInvoiceAddress method

// Messenger Chat Plugin
function loadMessengerChat() {

    var fake = document.getElementById('fb-fake-chat');
    fake.style.display = 'none';
    var chatbox = document.getElementById('fb-customer-chat');
    chatbox.setAttribute("page_id", "108924475061938");
    chatbox.setAttribute("attribution", "biz_inbox");

    window.fbAsyncInit = function() {
        FB.init({
        xfbml: true,
        version: 'v13.0'
        });
    };

    (function(d, s, id) {
        var js, fjs = d.getElementsByTagName(s)[0];
        if (d.getElementById(id)) return;
        js = d.createElement(s); js.id = id;
        js.src = 'https://connect.facebook.net/sv_SE/sdk/xfbml.customerchat.js';
        fjs.parentNode.insertBefore(js, fjs);
    }(document, 'script', 'facebook-jssdk'));

} // End of the loadMessengerChat method

// Preview an image
function previewImages (input) {

    // Get a image preview container
    var preview_container = document.getElementById(input.getAttribute('data-image-preview-container'));

    // Clear the container (fastest way)
    while (preview_container.firstChild) {
        preview_container.removeChild(preview_container.firstChild);
    }

    // Loop files
    for (var i = 0; i < input.files.length; i++) {

        // Create a file reader
        var reader = new FileReader();

        // Load the image
        reader.onload = function (e)
        {
            // Insert image (fastest way)
            preview_container.insertAdjacentHTML('beforeend', '<div class="preview"><img src="' + e.target.result + '" class="image" alt="Förhandsgranskning av foto" /></div>');
        };

        // Read the image
        reader.readAsDataURL(input.files[i]);
    }

} // End of the previewImages method