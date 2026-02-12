// Run when all javascript has been loaded
window.addEventListener('load', function(event) {

    // Prevent enter key to submit form
    document.addEventListener("keydown", function(event) {
        let types = ['text', 'password', 'select-one', 'select-multiple', 'email', 'number', 'checkbox'];
        if (event.key === 'Enter' && types.includes(event.target.type)) {
            let form = event.target.form;
            let index = Array.prototype.indexOf.call(form, event.target);
            form.elements[index + 1].focus();
            event.preventDefault();
        }
    });

    // Add close event
    document.querySelector('.annytab-layout-container .content .menu').addEventListener('click', function (event) {
        let button = document.querySelector('#mobile-menu');
        if(event.target.tagName === 'DIV' && button.children[0].classList.contains('fa-xmark')) {
            toggleMenu(button);
        } 
    }, false);

    // Enable buttons
    enableButtons();

}, false);

// Toggle menu
function toggleMenu(ctrl) {

    // Get the element
    let el = document.querySelector('.annytab-layout-container .content .menu');
    let icon = ctrl.children[0];

    // Alter menu
    if(icon.classList.contains('fa-bars')) {
        ctrl.setAttribute('aria-expanded', 'true');
        ctrl.setAttribute('aria-label', 'Stäng meny');
        icon.classList.remove('fa-bars');
        icon.classList.add('fa-xmark');
        el.style.maxHeight = '100%';
        el.style.height = '100%';
    }
    else {
        ctrl.setAttribute('aria-expanded', 'false');
        ctrl.setAttribute('aria-label', 'Öppna meny');
        icon.classList.remove('fa-xmark');
        icon.classList.add('fa-bars');
        el.style.maxHeight = '0';
    }
    
} // End of the toggleMenu method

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

// Perform an action on items in a list
function listFormAction(args) {

    // Disable buttons
    disableButtons();

    // Get all checkboxes
    let checkboxes = document.querySelectorAll('.select');
    let selection_error = document.querySelector('#selection-error').value;

    if(args[0] === 'new') {
        location.href = args[1];
    }
    else if (args[0] === 'edit') {

        // Loop checkboxes
        for(var i = 0; i < checkboxes.length; i++) {
            
            if(checkboxes[i].checked === true) {
                location.href = args[1] + checkboxes[i].getAttribute('data-id');
                return;
            }
        }

        // Output error information
        showNotice(selection_error, 'notice-error');

        // Enable buttons
        enableButtons();
    }
    else if (args[0] === 'send') {

        // Variables
        let url = "";
        let count = 0

        // Loop checkboxes
        for(var i = 0; i < checkboxes.length; i++) {
            
            if(checkboxes[i].checked === true) {
                url = args[1] + checkboxes[i].getAttribute('data-id');
                count += 1;
                break;
            }
        }

        // Output error information
        if(count === 0) {
            showNotice(selection_error, 'notice-error');
            enableButtons();
            return;
        }

        // Make a post request
        var xhr = new XMLHttpRequest();
        xhr.open('GET', url, true);
        xhr.onload = function () {

            if (xhr.status === 200) {

                // Get the response
                var data = JSON.parse(xhr.response);

                // Check the success status
                if (data.success === true) {
                    
                    // Check if we should redirect the user or show a message
                    if (data.url !== null && data.url !== '') {
                        location.href = data.url;
                    }
                    else {
                        showLogNotice(data.message);
                    } 
                }
                else {

                    // Output error information
                    showNotice(data.message, 'notice-error');
                }
            }
            else {

                // Output error information
                showNotice(xhr.status + ' - ' + xhr.statusText + ': ' + xhr.response, 'notice-error');
            }
        };
        xhr.onerror = function () {

            // Output error information
            showNotice(xhr.status + ' - ' + xhr.statusText + ': ' + xhr.response, 'notice-error');
        };
        xhr.send();

        // Enable buttons
        enableButtons();
    }
    else if (args[0] === 'delete') {

        // Create form data
        let fd = new FormData();

        // Loop checkboxes
        let count = 0
        for(var i = 0; i < checkboxes.length; i++) {

            if(checkboxes[i].checked === true) {
                fd.append('select', checkboxes[i].getAttribute('data-id'));
                count += 1;
            }
        }

        // Output error information
        if(count === 0) {
            showNotice(selection_error, 'notice-error');
            enableButtons();
            return;
        }
        
        // Make a post request
        var xhr = new XMLHttpRequest();
        xhr.open('DELETE', args[1], true);
        xhr.onload = function () {

            if (xhr.status === 200) {

                // Get the response
                var data = JSON.parse(xhr.response);

                // Check the success status
                if (data.success === true) {
                    
                    // Show an success response
                    showNotice(data.message, 'notice-success');
                }
                else {

                    // Output error information
                    showNotice(data.message, 'notice-error');
                }
            }
            else {

                // Output error information
                showNotice(xhr.status + ' - ' + xhr.statusText + ': ' + xhr.response, 'notice-error');
            }
        };
        xhr.onerror = function () {

            // Output error information
            showNotice(xhr.status + ' - ' + xhr.statusText + ': ' + xhr.response, 'notice-error');
        };
        xhr.send(fd);

        // Remove posts in list
        for(var i = 0; i < checkboxes.length; i++) {
            if(checkboxes[i].checked === true) {
                document.getElementById(checkboxes[i].getAttribute('data-id')).remove();
            }
        }
        
        // Enable buttons
        enableButtons();
    }

} // End of the listFormAction method

// Submit a form
async function submitForm(url, selector = '#inputForm') {
    
    // Disable buttons
    disableButtons();

    // Get the form
    var form = document.querySelector(selector);

    // Make sure that the form is valid
    if (url !== '/admin/auth/forgot_password' && await annytab.validation.valid(form) === false) { enableButtons(); return false; }

    // Get form data
    var fd = new FormData(form);

    // Post form data
    var xhr = new XMLHttpRequest();
    xhr.open('POST', url, true);
    xhr.onload = function () {

        if (xhr.status === 200) {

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
                    showNotice(data.message, 'notice-success');
                }
            }
            else
            {
                // Output error information
                showNotice(data.message, 'notice-error');
            }
        }
        else
        {
            // Output error information
            showNotice(xhr.status + ' - ' + xhr.statusText + ': ' + xhr.response, 'notice-error');
        }

        // Enable buttons
        enableButtons();
    };
    xhr.onerror = function ()
    {
        // Output error information
        showNotice(xhr.status + ' - ' + xhr.statusText + ': ' + xhr.response, 'notice-error');

        // Enable buttons
        enableButtons();
    };
    xhr.send(fd);

} // End of the submitForm method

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

// Notice
function showNotice(message, type) {
 
    // Create a div notice notice-error is-dismissible
    var div = document.createElement( 'div' );
    div.classList.add('notice', 'is-dismissible', type);
     
    // Add the message
    //var p = document.createElement('div');
    //div.appendChild(document.createTextNode(message));
    //p.appendChild(document.createHtmlNode(message));
    div.insertAdjacentHTML('beforeend', '<div>' + message + '</div>');

    // Add a dismiss button
    var b = document.createElement('button');
    b.setAttribute('type', 'button');
    b.setAttribute('title', 'Stäng meddelande');
    b.classList.add('notice-dismiss');
    b.innerHTML = '<i class="fa-solid fa-x"></i>';
    div.appendChild(b);
 
    // Insert notice after the first h1
    var form = document.getElementsByTagName('h1')[0];
    form.insertAdjacentElement('afterEnd', div);

    // Add click event listener
    b.addEventListener('click', function () {
        div.parentNode.removeChild(div);
    });

    // Set focus to message
    div.scrollIntoView();
    
} // End of the showNotice method

// Show a log notice
function showLogNotice(message) {

    // Get lines
    let lines = message.split(/\r?\n|\r|\n/g);
    let html = '';
    for (var i = 0; i < lines.length; i++) {

      if (lines[i] === '') {
        continue;
      }

      if (lines[i].includes('START') === true || lines[i].includes('END') === true) { 
        html += '<div style="color:#51A351;">' + lines[i] + '</div>';
      }
      else if (lines[i].includes('INF') === true) {
        html += '<div>' + lines[i] + '</div>';
      }
      else {
        html += '<div style="color:#ff0000;">' + lines[i] + '</div>';
      }
    }

    showNotice(html, 'notice-info');

  } // End of the showLogNotice method

// Open a modal
function openModal(title, message, callback, args) {

    // Add a modalbox
    let modal = document.createElement('div');
    modal.setAttribute('class', 'annytab-modalbox');
    modal.insertAdjacentHTML('beforeend',
        '<div class="wrapper">'
        + '<div class="padding">'
        + '<div class="content">'
        + '<div class="title">' + title + '</div>'
        + '<div class="message">' + message + '</div>'
        + '<div class="buttonpanel">'
        + '<input type="button" class="button ok" value="Ok" />'
        + '<input type="button" class="button cancel" value="Avbryt" />'
        + '</div></div>'
        + '</div></div>'
        + '<div class="close"></div >');
    document.body.appendChild(modal);

    // Get references
    let wrapper = modal.querySelector('.wrapper');
    let close = modal.querySelector('.close');
    let cancel = modal.querySelector('.cancel');
    let ok = modal.querySelector('.ok');

    // Fade in the container
    annytab.effects.fadeIn(modal, 1000, 'block');

    // Add close event
    close.addEventListener('click', function (event) {
        event.preventDefault();
        annytab.effects.fadeOut(modal, 1000);
        setTimeout(function () {
            document.body.removeChild(modal);
        }, 1000);
    }, false);

    // Add a close event for click outside wrapper
    modal.addEventListener('click', function (event) {
        event.preventDefault();
        if (event.target.contains(wrapper) === true) {
            annytab.effects.fadeOut(modal, 1000);
            setTimeout(function () {
                document.body.removeChild(modal);
            }, 1000);
        }
    }, false);

    // Add a cancel click event
    cancel.addEventListener('click', function (event) {
        event.preventDefault();
        cancel.setAttribute('disabled', true);
        ok.setAttribute('disabled', true);
        annytab.effects.fadeOut(modal, 1000);
        setTimeout(function () {
            document.body.removeChild(modal);
        }, 1000);
    }, false);

    // Add a ok click event
    ok.addEventListener('click', function (event) {
        event.preventDefault();
        ok.setAttribute('disabled', true);
        cancel.setAttribute('disabled', true);
        annytab.effects.fadeOut(modal, 1000);
        setTimeout(function () {
            document.body.removeChild(modal);
        }, 1000);
        callback(args);
    }, false);

} // End of the openModal method

// Add an option group
function addOptionGroup(event) {

    // Prevent a submit
    event.preventDefault();

    // Get name of option group
    let name = document.querySelector('#input-add-option-group');

    // Get container of option groups
    let container = document.querySelector('#option-groups');

    // Add option group
    container.insertAdjacentHTML('beforeend',
        '<div class="annytab-spacing-20"></div>'
        + '<div class="option-group">'
        + '<div class="row">'
        + '<input type="text" class="input-name" placeholder="Gruppnamn"value="' + name.value + '" onchange="updateOptionGroupName(event);" />'
        + '<button onclick="addOption(event);" class="add" title="Lägg till alternativ"><i class="fa-solid fa-plus"></i></button>'
        + '<button onclick="removeOptionGroup(event);" class="remove" title="Radera tillvalsgrupp"><i class="fa-solid fa-x"></i></button>'
        + '</div>'
        + '<div class="row">'
        + '<input type="hidden" name="OptionGroupName" value="' + name.value + '" />'
        + '<input type="text" name="OptionTitle" class="input-option" placeholder="Titel" value="" />'
        + '<input type="text" name="OptionProductCodeSuffix" class="input-option" placeholder="Tillägg artikelnummer" value="" data-validation-unique="Produktsuffix måste vara unika inom gruppen." />'
        + '<button onclick="addOption(event);" class="add" title="Lägg till alternativ"><i class="fa-solid fa-plus"></i></button>'
        + '<button onclick="removeOption(event);" class="remove"><i class="fa-solid fa-x"></i></button>'
        + '</div>'
        + '</div>');

    // Reset name
    name.value = "";

    // Set focus
    let nodes = container.querySelectorAll('input[name="OptionTitle');
    nodes[nodes.length - 1].focus();

} // End of the addOptionGroup method

// Update option group name
function updateOptionGroupName(event) {

    // Prevent a submit
    event.preventDefault();

    // Get the parent option group
    let parent = event.target.closest('.option-group');

    // Get all option group name controls
    let groups = parent.querySelectorAll('input[name="OptionGroupName"]');

    // Update names
    for(var i = 0; i < groups.length; i++) {
        groups[i].value = event.target.value;
    }

    // Set focus
    let nodes = parent.querySelectorAll('input[name="OptionTitle');
    nodes[nodes.length - 1].focus();

} // End of the updateOptionGroupName method

// Remove an option group
function removeOptionGroup(event) {

    // Prevent a submit
    event.preventDefault();

    // Remove the option group
    event.target.closest('.option-group').remove();

} // End of the removeOptionGroup method

// Add an option row
function addOption(event) {

    // Prevent a submit
    event.preventDefault();

    // Get parent option group
    let parent = event.target.closest('.option-group');

    // Get the group name
    let name = parent.querySelector('.input-name');

    // Add an option row
    parent.insertAdjacentHTML('beforeend', 
        '<div class="row">'
        + '<input type="hidden" name="OptionGroupName" value="' + name.value + '" />'
        + '<input type="text" name="OptionTitle" class="input-option" placeholder="Titel" value="" />'
        + '<input type="text" name="OptionProductCodeSuffix" class="input-option" placeholder="Tillägg artikelnummer" value="" data-validation-unique="Produktsuffix måste vara unika inom gruppen." />'
        + '<button onclick="addOption(event);" class="add" title="Lägg till alternativ"><i class="fa-solid fa-plus"></i></button>'
        + '<button onclick="removeOption(event);" class="remove"><i class="fa-solid fa-x"></i></button>'
        + '</div>');

    // Set focus
    let nodes = parent.querySelectorAll('input[name="OptionTitle');
    nodes[nodes.length - 1].focus();

} // End of the addOption method

// Remove an option
function removeOption(event) {

    // Prevent a submit
    event.preventDefault();

    // Remove the option group
    event.target.closest('.row').remove();

} // End of the removeOption method

// Open a tab
async function openTab(event, id) {

    // Get the form
    var form = document.querySelector('#inputForm');

    // Make sure that the form is valid
    let notice = document.querySelector('.notice-warning');
    if (await annytab.validation.valid(form) === false) {
        if(!notice) {
            showNotice('Var noga med att kontrollera formuläret för fel innan du sparar, kolla under alla flikar.', 'notice-warning');
        }
    }
    else if(notice) {
        document.querySelector('.notice-warning').remove();
    }

    var tabs = form.querySelectorAll('.form-tab');
    for(var i = 0; i < tabs.length; i++) {
        tabs[i].setAttribute('style', 'display:none;');
    }
    var links = document.querySelectorAll('.nav-tab');
    for(var i = 0; i < links.length; i++) {
        links[i].classList.remove('nav-tab-active');
    }
    document.getElementById(id).setAttribute('style', 'display:block;');
    event.target.classList.add('nav-tab-active')

} // End of the openTab method

// Delete an image
function deleteImage(filename) {

    // Variables
    var form = document.getElementById("inputForm");
    var img = document.getElementById(filename);

    // Remove the image
    img.parentElement.remove();
    form.insertAdjacentHTML('beforeend', '<input type="hidden" name="DeleteImage" value="'+ filename +'" />');
    
} // End of the deleteImage method

// Find products
function findProducts(event) {

    // Make sure that we have at least 2 characters
    if(event.target.value.length > 2) {
        let parent = event.target.closest('.row');
        let results = parent.querySelector('.product-search-result');
        results.style.display = 'block';
        var xhr = new XMLHttpRequest();
        xhr.open('GET', '/admin/produkt/select/' + event.target.value, true);
        xhr.onload = function () {
            if (xhr.status === 200) {
                while (results.firstChild) results.removeChild(results.firstChild);
                results.insertAdjacentHTML('beforeend', xhr.response);
            }
            else {
                console.log(xhr.status + " - " + xhr.statusText);
            }
        };
        xhr.onerror = function () {
            console.log(xhr.status + " - " + xhr.statusText);
        };
        xhr.send();
    }
    
} // End of the findProducts method

// Add a product
function addProductItem(event, product) {

    // Prevent a submit
    event.preventDefault();

    // Get a parent row
    let parent = event.target.closest('.row');

    // Set values
    parent.querySelector('.id').value = product.Id;
    parent.querySelector('.search').value = product.ProductCode;
    parent.querySelector('.title').value = product.Title;
    parent.querySelector('.quantity').value = 1
    parent.querySelector('.price').value = product.UnitPrice;
    let ordinary_price = parent.querySelector('.ordinary-price');
    if(ordinary_price != null && typeof(ordinary_price) !== 'undefined') {
        ordinary_price.value = product.UnitPrice;
    }
    
    // Close search results
    parent.querySelector('.product-search-result').style.display = 'none';

} // End of the addProductItem method

// Add a product item row
function addProductItemRow(event, prefix) {
    
    // Prevent a submit
    event.preventDefault();

    // Get parent contaienr
    let parent = document.querySelector('.product-items.' + prefix.toLowerCase());

    // Add an product item row
    parent.insertAdjacentHTML('beforeend', 
        '<div class="row">'
        + '<input type="hidden" name="' + prefix + 'ItemProductId" class="id" value="" />'
        + '<input type="hidden" name="' + prefix + 'ItemOptions" class="options" value="" />'
        + '<input type="hidden" name="' + prefix + 'ItemOrdinaryPrice" class="ordinary-price" value="" />'
        + '<input type="text" name="' + prefix + 'ProductSearch" class="input-product-item search" placeholder="Sök produkt" value="" oninput="findProducts(event);" />'
        + '<div class="product-search-result"></div>'
        + '<input type="text" name="' + prefix + 'ItemProductName" class="input-product-item title" placeholder="Titel" value="" readonly />'
        + '<input type="number" name="' + prefix + 'ItemQuantity" class="input-product-item quantity" placeholder="Antal" value="" step="any" />'
        + '<input type="number" name="' + prefix + 'ItemUnitPrice" class="input-product-item price" placeholder="Pris" value="" readonly />'
        + '<button onclick="addProductItemRow(event,\'' + prefix + '\');" class="add" title="Lägg till rad"><i class="fa-solid fa-plus"></i></button>'
        + '<button onclick="removeProductItemRow(event);" class="remove" title="Radera rad"><i class="fa-solid fa-x"></i></button>'
        + '</div>'
        );

    // Set focus
    let nodes = parent.querySelectorAll('input[name="'+ prefix + 'ProductSearch"]');
    nodes[nodes.length - 1].focus();

} // End of the addProductItemRow method

// Remove an product item row
function removeProductItemRow(event) {

    // Prevent a submit
    event.preventDefault();

    // Remove the option group
    event.target.closest('.row').remove();

} // End of the removeProductItemRow method

// Close order items search result
function closeProductSearchResult(event) {

    let parent = event.target.closest('.row');
    parent.querySelector('.product-search-result').style.display = 'none';

} // End of the closeProductSearchResult method

// Toogle a select menu
function toogleSelectMenu(event) {

    // Get the specific dropdown
    let dropdown = event.target.closest('.select-menu').querySelector('.dropdown');
    let visible = isVisible(dropdown);

    // Close all dropdowns
    let dropdowns = document.querySelectorAll('.dropdown');
    dropdowns.forEach(element => {
        element.style.display = "none";
    });

    // Open the dropdown
    if(visible === false){
        dropdown.style.display = "block";
    }
    
} // End of the toogleSelectMenu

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

// Check if an element is visible
function isVisible(e) {
    return !!( e.offsetWidth || e.offsetHeight || e.getClientRects().length );
} // End of the isVisible method