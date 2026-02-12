var annytab = annytab || {};
annytab.tagInput = (function() {

    'use_strict';

    // Add container events
    function addContainerEvents(lb) {

        // Add a click event
        window.onload = lb.wrapper.addEventListener('click', function(event) {
            lb.input.focus();        
        }, false);

        // Add a keydown event
        window.onload = lb.input.addEventListener('keydown', function(event) {
            var str = lb.input.value.trim(); 
            if(!!(~[13, 188].indexOf(event.keyCode))) {
                event.preventDefault();
                lb.input.value = "";
                if(str !== "") {
                    lb.addTag(str);
                }
            }
        }, false);

    } // End of the addContainerEvents method

    // Add tag events
    function addTagEvents(lb, closeIcon) {

        window.onload = closeIcon.addEventListener('click' , function(event) {
            event.preventDefault();
            var tag = this.parentNode;
            for(var i = 0; i < lb.wrapper.childNodes.length; i++){
                if(lb.wrapper.childNodes[i] === tag) {
                    lb.deleteTag(tag, i);
                }    
            }
        }, false);

    } // End of the addTagEvents method

    // Public methods
    return {

        addTag: function(string) {

            // Check for errors 
            if (this.options.max !== null && this.arr.length >= this.options.max) {
                console.error('Max tags limit reached');
                return;
            }
            if (!this.options.duplicate && this.arr.indexOf(string) !== -1) {
                console.error('Duplicate found "' + string + '" ')
                return;
            }
                
            // Add tag to array
            this.arr.push(string);

            // Create a tag
            let tag = document.createElement('span');
            tag.className = this.options.tagClass;
            tag.innerText = string;

            // Create a close icon
            var closeIcon = document.createElement('a');
            closeIcon.innerHTML = '&times;';
            addTagEvents(this, closeIcon);

            // Append the close icon to the tag
            tag.appendChild(closeIcon);

            // Add tag to wrapper
            this.wrapper.insertBefore(tag, this.input);
            this.original_input.value = this.arr.join(',');

        },
        deleteTag: function(tag, i) {

            // Remove the tag
            tag.remove();
    
            // Remove data about the tag
            this.arr.splice(i , 1);
            this.original_input.value = this.arr.join(',');
    
        },
        init: function(input) {
            
            // Set options
            this.options = { wrapperClass: 'annytab-tags-input-wrapper', tagClass: 'tag', duplicate: false, max: 20 };
            this.original_input = input;
            this.arr = [];
            
            // Build user interface
            this.wrapper = document.createElement('div');
            this.input = document.createElement('input');
            this.wrapper.append(this.input);
            this.wrapper.classList.add(this.options.wrapperClass);
            this.original_input.setAttribute('hidden' , 'true');
            this.original_input.parentNode.insertBefore(this.wrapper , this.original_input);

            // Add events
            addContainerEvents(this);

            // Add data
            if(this.original_input.value !== '') {
                var array = this.original_input.value.split(',');
                for(var i = 0; i < array.length; i++) {
                    this.addTag(array[i]);
                }
            }
        }  
    }

})();