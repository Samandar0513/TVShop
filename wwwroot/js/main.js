/**
 * TV Shop - Main JavaScript File
 */

(function ($) {
    'use strict';

    /*------------------
        Preloader
    --------------------*/
    $(window).on('load', function () {
        $(".loader").fadeOut();
        $("#preloder").delay(200).fadeOut("slow");

        /*------------------
            Gallery filter
        --------------------*/
        $('.filter__controls li').on('click', function () {
            $('.filter__controls li').removeClass('active');
            $(this).addClass('active');
        });
        if ($('.filter__gallery').length > 0) {
            var containerEl = document.querySelector('.filter__gallery');
            var mixer = mixitup(containerEl);
        }
    });

    /*------------------
        Background Set
    --------------------*/
    $('.set-bg').each(function () {
        var bg = $(this).data('setbg');
        $(this).css('background-image', 'url(' + bg + ')');
    });

    //Offcanvas Menu
    $(".canvas-open").on('click', function () {
        $(".offcanvas-menu-wrapper").addClass("show-offcanvas-menu-wrapper");
        $(".offcanvas-menu-overlay").addClass("active");
    });

    $(".canvas-close, .offcanvas-menu-overlay").on('click', function () {
        $(".offcanvas-menu-wrapper").removeClass("show-offcanvas-menu-wrapper");
        $(".offcanvas-menu-overlay").removeClass("active");
    });

    // Search model
    $('.search-switch').on('click', function () {
        $('.search-model').fadeIn(400);
    });

    $('.search-close-switch').on('click', function () {
        $('.search-model').fadeOut(400, function () {
            $('#search-input').val('');
        });
    });

    /*------------------
		Navigation
	--------------------*/
    $(".mobile-menu").slicknav({
        prependTo: '#mobile-menu-wrap',
        allowParentLinks: true
    });

    /*------------------
        Hero Slider
    --------------------*/
    $(".hero-slider").owlCarousel({
        loop: true,
        margin: 0,
        items: 1,
        dots: true,
        animateOut: 'fadeOut',
        animateIn: 'fadeIn',
        smartSpeed: 1200,
        autoHeight: false,
        autoplay: true,
    });

    /*------------------
        Testimonial Slider
    --------------------*/
    $(".testimonial-slider").owlCarousel({
        loop: true,
        margin: 0,
        items: 1,
        dots: false,
        nav: true,
        navText: ["<i class='fa fa-angle-left'></i>", "<i class='fa fa-angle-right'></i>"],
        smartSpeed: 1200,
        autoHeight: false,
        autoplay: true,
    });

    /*------------------
        Magnific Popup
    --------------------*/
    $('.video-popup').magnificPopup({
        type: 'iframe'
    });

    /*------------------
        Date Picker
    --------------------*/
    $(".datepicker").datepicker({
        dateFormat: "dd.mm.yy",
        minDate: 0
    });

    /*------------------
        Nice Select
    --------------------*/
    $("select").niceSelect();

    /*------------------
        Quantity Change
    --------------------*/
    var proQty = $('.pro-qty');
    proQty.prepend('<span class="dec qtybtn">-</span>');
    proQty.append('<span class="inc qtybtn">+</span>');
    proQty.on('click', '.qtybtn', function () {
        var $button = $(this);
        var oldValue = $button.parent().find('input').val();
        if ($button.hasClass('inc')) {
            var newVal = parseFloat(oldValue) + 1;
        } else {
            // Don't allow decrementing below zero
            if (oldValue > 0) {
                var newVal = parseFloat(oldValue) - 1;
            } else {
                newVal = 0;
            }
        }
        $button.parent().find('input').val(newVal);
    });

    /*------------------
        Alert Auto Hide
    --------------------*/
    setTimeout(function() {
        $('.alert').fadeOut('slow');
    }, 5000);

    /*------------------
        Form Validation
    --------------------*/
    $('form').on('submit', function(e) {
        var isValid = true;
        
        $(this).find('input[required], textarea[required], select[required]').each(function() {
            if ($(this).val() === '') {
                isValid = false;
                $(this).addClass('is-invalid');
            } else {
                $(this).removeClass('is-invalid');
            }
        });

        // Email validation
        $(this).find('input[type="email"]').each(function() {
            var email = $(this).val();
            var emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
            if (!emailRegex.test(email)) {
                isValid = false;
                $(this).addClass('is-invalid');
            }
        });

        if (!isValid) {
            e.preventDefault();
            showNotification('Iltimos, barcha maydonlarni to\'g\'ri to\'ldiring!', 'error');
        }
    });

    /*------------------
        Notification Function
    --------------------*/
    function showNotification(message, type) {
        var alertClass = 'alert-info';
        if (type === 'success') alertClass = 'alert-success';
        if (type === 'error') alertClass = 'alert-danger';
        if (type === 'warning') alertClass = 'alert-warning';

        var notification = $('<div class="alert ' + alertClass + ' alert-dismissible fade show" role="alert">' +
            message +
            '<button type="button" class="close" data-dismiss="alert" aria-label="Close">' +
            '<span aria-hidden="true">&times;</span>' +
            '</button>' +
            '</div>');

        $('body').prepend(notification);

        setTimeout(function() {
            notification.fadeOut('slow', function() {
                $(this).remove();
            });
        }, 3000);
    }

    /*------------------
        Scroll to Top
    --------------------*/
    var scrollToTopBtn = $('<button id="scrollToTop" title="Go to top"><i class="fa fa-arrow-up"></i></button>');
    $('body').append(scrollToTopBtn);

    $(window).scroll(function() {
        if ($(this).scrollTop() > 300) {
            $('#scrollToTop').fadeIn();
        } else {
            $('#scrollToTop').fadeOut();
        }
    });

    $('#scrollToTop').on('click', function() {
        $('html, body').animate({scrollTop: 0}, 600);
        return false;
    });

    /*------------------
        Cart Badge Update
    --------------------*/
    function updateCartBadge() {
        $.ajax({
            url: '/Cart/GetCartCount',
            type: 'GET',
            success: function(data) {
                if (data.count > 0) {
                    $('.cart-badge').text(data.count).show();
                } else {
                    $('.cart-badge').hide();
                }
            }
        });
    }

    // Update cart badge on page load
    if ($('.cart-badge').length) {
        updateCartBadge();
    }

    /*------------------
        Add to Cart Animation
    --------------------*/
    $('.add-to-cart-btn').on('click', function(e) {
        var btn = $(this);
        btn.addClass('loading');
        btn.prop('disabled', true);

        setTimeout(function() {
            btn.removeClass('loading');
            btn.prop('disabled', false);
            showNotification('Mahsulot savatga qo\'shildi!', 'success');
            updateCartBadge();
        }, 1000);
    });

    /*------------------
        Image Zoom
    --------------------*/
    if ($('.product-image').length) {
        $('.product-image').magnificPopup({
            type: 'image',
            gallery: {
                enabled: true
            }
        });
    }

    /*------------------
        Star Rating
    --------------------*/
    $('.star-rating').each(function() {
        var rating = $(this).data('rating');
        var stars = $(this);
        for (var i = 1; i <= 5; i++) {
            if (i <= rating) {
                stars.append('<i class="fa fa-star"></i>');
            } else if (i - 0.5 <= rating) {
                stars.append('<i class="fa fa-star-half-o"></i>');
            } else {
                stars.append('<i class="fa fa-star-o"></i>');
            }
        }
    });

    /*------------------
        Price Range Slider
    --------------------*/
    if ($("#price-range").length) {
        $("#price-range").slider({
            range: true,
            min: 0,
            max: 30000000,
            values: [0, 30000000],
            slide: function(event, ui) {
                $("#amount").val(ui.values[0].toLocaleString() + " - " + ui.values[1].toLocaleString() + " so'm");
            }
        });
        $("#amount").val($("#price-range").slider("values", 0).toLocaleString() +
            " - " + $("#price-range").slider("values", 1).toLocaleString() + " so'm");
    }

    /*------------------
        Booking Form Validation
    --------------------*/
    $('#booking-form').on('submit', function(e) {
        var checkIn = $('#date-in').val();
        var checkOut = $('#date-out').val();

        if (!checkIn || !checkOut) {
            e.preventDefault();
            showNotification('Iltimos, sanalarni tanlang!', 'error');
            return false;
        }

        if (new Date(checkIn) >= new Date(checkOut)) {
            e.preventDefault();
            showNotification('Chiqish sanasi kirish sanasidan kechroq bo\'lishi kerak!', 'error');
            return false;
        }
    });

    /*------------------
        Confirm Delete
    --------------------*/
    $('.delete-confirm').on('click', function(e) {
        if (!confirm('Rostdan ham o\'chirmoqchimisiz?')) {
            e.preventDefault();
            return false;
        }
    });

    /*------------------
        Copy to Clipboard
    --------------------*/
    $('.copy-btn').on('click', function() {
        var text = $(this).data('copy');
        var $temp = $("<input>");
        $("body").append($temp);
        $temp.val(text).select();
        document.execCommand("copy");
        $temp.remove();
        showNotification('Nusxa olindi!', 'success');
    });

    /*------------------
        Number Format
    --------------------*/
    $('.format-number').each(function() {
        var num = $(this).text();
        $(this).text(parseFloat(num).toLocaleString());
    });

    /*------------------
        Load More
    --------------------*/
    $('.load-more-btn').on('click', function(e) {
        e.preventDefault();
        var btn = $(this);
        var container = $(btn.data('container'));
        var page = parseInt(btn.data('page')) + 1;

        btn.text('Yuklanmoqda...').prop('disabled', true);

        $.ajax({
            url: btn.data('url'),
            type: 'GET',
            data: { page: page },
            success: function(data) {
                container.append(data);
                btn.data('page', page);
                btn.text('Ko\'proq yuklash').prop('disabled', false);

                if (data.trim().length === 0) {
                    btn.hide();
                }
            },
            error: function() {
                showNotification('Xatolik yuz berdi!', 'error');
                btn.text('Ko\'proq yuklash').prop('disabled', false);
            }
        });
    });

    /*------------------
        Lazy Loading Images
    --------------------*/
    if ('IntersectionObserver' in window) {
        var imageObserver = new IntersectionObserver(function(entries, observer) {
            entries.forEach(function(entry) {
                if (entry.isIntersecting) {
                    var image = entry.target;
                    image.src = image.dataset.src;
                    image.classList.remove('lazy');
                    imageObserver.unobserve(image);
                }
            });
        });

        document.querySelectorAll('img.lazy').forEach(function(img) {
            imageObserver.observe(img);
        });
    }

    /*------------------
        Print Invoice
    --------------------*/
    $('.print-invoice').on('click', function() {
        window.print();
    });

})(jQuery);

/*------------------
    Scroll to Top Button Styles
--------------------*/
var style = document.createElement('style');
style.innerHTML = `
    #scrollToTop {
        position: fixed;
        bottom: 30px;
        right: 30px;
        z-index: 99;
        border: none;
        outline: none;
        background-color: #dfa974;
        color: white;
        cursor: pointer;
        padding: 15px;
        border-radius: 50%;
        font-size: 18px;
        width: 50px;
        height: 50px;
        display: none;
        box-shadow: 0 4px 8px rgba(0,0,0,0.2);
        transition: all 0.3s;
    }
    #scrollToTop:hover {
        background-color: #c78c5b;
        transform: translateY(-3px);
        box-shadow: 0 6px 12px rgba(0,0,0,0.3);
    }
    .is-invalid {
        border-color: #dc3545 !important;
    }
    .loading {
        opacity: 0.6;
        pointer-events: none;
    }
`;
document.head.appendChild(style);