$(function () {
    // Initialize price range slider
    var minVal = parseInt($("#min-price").val()) || 0;
    var maxVal = parseInt($("#max-price").val()) || 1000;

    if ($("#price-range").length) {
        $("#price-range").slider({
            range: true,
            min: 0,
            max: 1000,
            values: [minVal, maxVal],
            slide: function (event, ui) {
                $("#min-price").val(ui.values[0]);
                $("#max-price").val(ui.values[1]);
            }
        });
    }

    // Quick view works on both the home page and catalog, including dynamically rendered cards.
    $(document).on('click', '.quick-view-btn', function () {
        var productId = $(this).data('product-id') || $(this).data('id');
        if (!productId) return;

        var modalElement = document.getElementById('quickViewModal');
        if (!modalElement) {
            $('body').append('<div class="modal fade" id="quickViewModal" tabindex="-1" aria-labelledby="quickViewTitle" aria-hidden="true"><div class="modal-dialog modal-lg modal-dialog-centered"><div class="modal-content"><div class="modal-header"><h2 class="modal-title fs-5" id="quickViewTitle">Product quick view</h2><button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button></div><div class="modal-body"></div></div></div></div>');
            modalElement = document.getElementById('quickViewModal');
        }

        var body = modalElement.querySelector('.modal-body');
        body.innerHTML = '<div class="py-5 text-center" role="status">Loading product details…</div>';
        bootstrap.Modal.getOrCreateInstance(modalElement).show();
        fetch('/Products/QuickView/' + productId)
            .then(function (response) { if (!response.ok) throw new Error('Unable to load product'); return response.text(); })
            .then(function (html) { body.innerHTML = html; })
            .catch(function () { body.innerHTML = '<div class="alert alert-danger mb-0">Product details could not be loaded. Please try again.</div>'; });
    });

    // Search suggestions use real catalog products and remain keyboard accessible through jQuery UI.
    if ($('#search-input, #header-search, #home-search').length) {
        $('#search-input, #header-search, #home-search').autocomplete({
            source: function (request, response) {
                $.getJSON('/Products/SearchSuggestions', { term: request.term })
                    .done(function (data) {
                        response((data.results || []).map(function (item) {
                            return { id: item.id, label: item.name, value: item.name, category: item.category, image: item.image };
                        }));
                    })
                    .fail(function () { response([]); });
            },
            minLength: 2,
            delay: 220,
            select: function (event, ui) {
                if (ui.item && ui.item.id) window.location.href = '/Products/Details/' + encodeURIComponent(ui.item.id);
            }
        }).each(function () {
            var input = $(this);
            var autocomplete = input.data('ui-autocomplete');
            if (!autocomplete) return;
            autocomplete._renderItem = function (ul, item) {
                var row = $('<div>').addClass('search-suggestion');
                $('<img>').attr({ src: item.image || '/images/default-product.png', alt: '', loading: 'lazy' }).appendTo(row);
                var label = $('<span>');
                $('<strong>').text(item.label).appendTo(label);
                $('<small>').text(item.category || 'Electronics').appendTo(label);
                label.appendTo(row);
                return $('<li>').append(row).appendTo(ul);
            };
        });
    }
    // Buy now reuses the existing AddToCart action, then continues to the authenticated checkout route.
    $(document).on('click', '.buy-now-button', function (event) {
        event.preventDefault();
        var button = $(this);
        var form = button.closest('form');
        var feedback = form.find('.buy-now-feedback');
        button.prop('disabled', true);
        feedback.text('Adding this product to your cart…');
        $.ajax({
            url: form.attr('action'),
            type: 'POST',
            data: form.serialize(),
            headers: { 'X-Requested-With': 'XMLHttpRequest' }
        }).done(function (result) {
            if (result && result.success) {
                window.location.href = '/cart/checkout';
                return;
            }
            feedback.text(result && result.message ? result.message : 'This product could not be added. Please try again.');
        }).fail(function () {
            feedback.text('This product could not be added. Please try again.');
        }).always(function () { button.prop('disabled', false); });
    });
    // Search clear action leaves the field ready for a new catalog query.
    $('.store-search').each(function () {
        var form = $(this);
        var input = form.find('input[name="searchTerm"]');
        var clear = form.find('.search-clear');
        var updateClear = function () { clear.prop('hidden', !input.val()); };
        input.on('input', updateClear);
        clear.on('click', function () {
            input.val('').trigger('input').trigger('focus');
            updateClear();
        });
        updateClear();
    });
    // Update price display when range changes
    $('input[name="minPrice"], input[name="maxPrice"]').on('change', function () {
        $('#filter-form').trigger('submit');
    });

    // Star rating interaction
   
    // Sort the currently rendered reviews without changing review data or pagination state.
    $('#review-sort').on('change', function () {
        var mode = $(this).val();
        var reviews = $('.review-list .customer-review').get();
        reviews.sort(function (a, b) {
            var ratingDifference = Number(a.dataset.rating) - Number(b.dataset.rating);
            var dateDifference = Date.parse(a.dataset.date) - Date.parse(b.dataset.date);
            if (mode === 'oldest') return dateDifference;
            if (mode === 'rating-high') return ratingDifference * -1 || dateDifference * -1;
            if (mode === 'rating-low') return ratingDifference || dateDifference * -1;
            return dateDifference * -1;
        });
        $('.review-list').append(reviews);
    });
});




