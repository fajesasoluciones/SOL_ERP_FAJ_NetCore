
; (function (root, factory) {
    var define = define || {};
    if (typeof define === 'function' && define.amd)
        define([], factory);
    else if (typeof exports === 'object' && typeof module === 'object')
        module.exports = factory();
    else if (typeof exports === 'object')
        exports["FajesaConfig"] = factory();
    else
        root.FajesaConfig = factory();
}(this, function () {

    var CURRENT_URL = window.location.href.split('#')[0].split('?')[0],
        $BODY = $('body'),
        $MENU_TOGGLE = $('#menu_toggle'),
        $SIDEBAR_MENU = $('#sidebar-menu'),
        $SIDEBAR_FOOTER = $('.sidebar-footer'),
        $LEFT_COL = $('.left_col'),
        $RIGHT_COL = $('.right_col'),
        $TOP_NAV = $('.top_nav'),
        $NAV_MENU = $('.nav_menu'),
        $FOOTER = $('footer'),
        $TAB_MODULE = $('#kallpaTabs'),
        $TAB_MODULE_CONTENT = $('#kallpaTabsContents'),
        $TAB_MODULE_CONTENT_TAB = ".tab-pane",
        $TAB_MODULE_MENU = $('.application-menu-tab'),
        $TAB_MODULE_MENU_CONTENT = $('.application-menu-tab-content')
        ;

    var FajesaConfig = {
        AplicationContentHeight: function () {
            var contentHeight = $(window).height();
            if (FajesaConfig.Execute) {
                contentHeight -= 85;
                $('.left_col_app_id').css('height', contentHeight);
                $RIGHT_COL.css('min-height', contentHeight);
                $TAB_MODULE_CONTENT.height(contentHeight - 10);
                $TAB_MODULE_MENU_CONTENT.height(contentHeight - 40);
                $TAB_MODULE_MENU.css('min-height', contentHeight - 40);
                $('.navbar-nav-scroll-over').height(contentHeight - 40);
            }
            else {
                $('.left_col_app_id').css('height', contentHeight);
                $RIGHT_COL.css('min-height', contentHeight);
                $TAB_MODULE_CONTENT.height(contentHeight);
                $TAB_MODULE_MENU_CONTENT.height(contentHeight - 40);
                $TAB_MODULE_MENU.css('min-height', contentHeight - 40);
                $('.navbar-nav-scroll-over').height(contentHeight - 40);
            }
        },
        CreateApplicationTabMenu: function ($li, title, url, tabName) {
            var tabId = 'tabId-' + tabName;
            var panelId = 'tabpanel-' + tabName;
            var close = '<a href="#" class="btn-iframe-close" data-widget="iframe-close" data-type="only-this"><i class="fa fa-times"></i></a>';
            var newNavItem = '<li class="nav-item">' + close + '<a class="nav-link active" id="' + tabId + '" data-sidebar="menu" data-toggle="tab" href="#' + panelId + '" role="tab" aria-controls="' + tabName + '" aria-selected="true">' + title + '</a></li>';
            var newTabItem = '<div class="tab-pane fade active show" id="' + panelId + '" role="tabpanel" aria-labelledby="' + tabId + '"><div class="preloader position-absolute" ><div class="jumper"><div></div><div></div><div></div></div></div><iframe class="ifrma-tab-panel" src="' + url + '"></iframe></div>';
            $TAB_MODULE.find("a").removeClass("active");
            $TAB_MODULE_CONTENT.find($TAB_MODULE_CONTENT_TAB).removeClass("active show");
            $TAB_MODULE.append(unescape(escape(newNavItem)));
            $TAB_MODULE_CONTENT.append(unescape(escape(newTabItem)));
            $li.parent().find("li").removeClass("active active-sm current-page");
            $li.addClass('active current-page');
            var $loadingScreen = $('#kallpaTabsContents .preloader');
            $('#' + panelId + " iframe").load(function () {
                $loadingScreen.fadeOut();
            });
        },
        SwitchApplicationTabMenu: function (tabName) {
            var $item = $('#tabId-' + tabName);
            var $li = $('#sidebarmenu-' + tabName);
            $('#tabpanel-' + tabName + " .active").tab('dispose').removeClass('active');
            $item.tab('show');
            $item.addClass('active');
            $li.parent().find("li").removeClass("active active-sm current-page");
            $li.addClass('active current-page');
        },
        Execute: $BODY.find('.application-tab-content').length === 0,
        //PageRequestManager: Sys.WebForms.PageRequestManager.getInstance(),
        CreateTabMenu: function (title, url, menuTabName) {
            var menuTabId = 'menuTabId-' + menuTabName;
            var menuPanelId = 'menuTabpanel-' + menuTabName;
            var close = '<span class="btn-iframe-close pull-right" style="position: initial !important;" data-type="only-this"><i class="fa fa-times"></i></span>';
            var newNavItem = '<a class="nav-link active pl-2 pr-1" id="' + menuTabId + '" data-toggle="pill" href="#' + menuPanelId + '" role="tab" aria-controls="' + menuTabName + '" aria-selected="false"><div class="d-inline-flex w-100"><span class="text-truncate w-100">' + title + '</span>' + close + '</div></a>';
            var newTabItem = '<div class="tab-pane text-left fade active show" id="' + menuPanelId + '" role="tabpanel" aria-labelledby="' + menuTabId + '"><div class="preloader position-absolute" ><div class="jumper"><div></div><div></div><div></div></div></div><iframe class="ifrma-tab-panel" src="' + url + '"></iframe></div>';
            $TAB_MODULE_MENU.find("a").removeClass("active");
            $TAB_MODULE_MENU_CONTENT.find($TAB_MODULE_CONTENT_TAB).removeClass("active show");
            $TAB_MODULE_MENU.append(unescape(escape(newNavItem)));
            $TAB_MODULE_MENU_CONTENT.append(unescape(escape(newTabItem)));
            var $loadingScreen = $('.application-menu-tab-content .tab-pane.active .preloader');
            $('#' + menuPanelId + " iframe").load(function () {
                $loadingScreen.fadeOut();
            });
            //$li.parent().find("li").removeClass("active active-sm current-page");
            //$li.addClass('active current-page');
        },
        SwitchTabMenu: function (menuTabName) {
            var $item = $('#menuTabId-' + menuTabName);
            $('#menuTabpanel-' + menuTabName + " .active").tab('dispose').removeClass('active');
            $item.tab('show');
            $item.addClass('active');
            //$li.parent().find("li").removeClass("active active-sm current-page");
            //$li.addClass('active current-page');
        },
        CloseApplicationTabMenu: function (element) {
            var $navClose = $(element);
            var $navItem = $navClose.parent('.nav-item');
            var $navItemParent = $navItem.parent();
            var navItemIndex = $navItem.index();
            var tabId = $navClose.siblings('.nav-link').attr('aria-controls');
            $navItem.remove();
            $("#tabpanel-" + tabId).remove();
            var prevNavItemIndex = navItemIndex - 1;
            FajesaConfig.SwitchApplicationTabMenu($navItemParent.children().eq(prevNavItemIndex).find('a.nav-link').attr('aria-controls'));
        },
        CloseTabMenu: function (element) {
            var $navClose = $(element);
            var $navItem = $navClose.parent().parent();
            var $navItemParent = $navItem.parent();
            var navItemIndex = $navItem.index();
            var tabId = $navItem.attr('aria-controls');
            var prevNavItemIndex = navItemIndex === 0 ? 0 : navItemIndex - 1;
            $navItem.remove();
            $("#menuTabpanel-" + tabId).remove();
            //if ($navItemParent.children().length > 0) {
            //    FajesaConfig.SwitchTabMenu($navItemParent.children().eq(prevNavItemIndex).attr('aria-controls'));
            //}
        },
        GridViewRowCommand: function (idcontrol) {
            var td = $(idcontrol).closest('td');
            var b = td.find("[type='submit']");
            //td.parent().parent().find('tr').removeClass('bg-warning')
            //td.parent().addClass('bg-warning')
            __doPostBack(b[0].name, '');
            return false;
        },
        ExecuteCommand: function (name) {
            __doPostBack(name, '');
            return false;
        },
        ClearControls: function (container) {
            $("#" + container).find('.form-control-clearvalue').each(function () {
                switch (this.type) {
                    case 'password':
                    case 'text':
                    case 'textarea':
                    case 'file':
                    case 'date':
                    case 'number':
                    case 'tel':
                    case 'email':
                        $(this).val('');
                        break;
                    case 'checkbox':
                    case 'radio':
                        this.checked = true;
                        break;
                    case 'select-one':
                    case 'select-multiple':
                        if ($(this).hasClass('select2')) {
                            $(this).val(null).trigger('change');
                        }
                        if ($(this).hasClass('select2-multiple')) {
                            $(this).val(null).trigger('change');
                        }
                        else {
                            $(this).val('');
                        }
                        break;
                    case undefined:
                    default:
                        $(this).find('[type="text"]').val('');
                        $(this).find('[type="number"]').val('');
                        $(this).find('[type="hidden"]').val('');
                        $(this).find('textarea').val('');
                        $(this).find('select').val('');
                        $(this).find('[type="checkbox"]').attr('checked', true);
                        $(this).find('.select2').val(null).trigger('change');
                        $(this).find('.select2-multiple').val(null).trigger('change');
                        break;
                }
            });
        },
        Validate: function (container) {
            var isValid = true;
            $(container).find('.form-control-validate').each(function () {
                if (!$(this).valid()) {
                    isValid = false;
                }
            });
            return isValid;
        },
        ModalMessage: {
            Confirm: {
                Open: function (idcontrol, msg) {
                    var b = $('[id$="' + idcontrol + '"]');
                    $('.modal-confirm-message-eventvalue').html(b[0].name);
                    $('.modal-confirm-message-body').html(msg);
                    $('.modal-confirm-message').modal({ show: true, backdrop: 'static', keyboard: true });
                    return false;
                },
                OpenFromGridView: function (idcontrol, msg) {
                    var td = $(idcontrol).closest('td');
                    var b = td.find("[type='submit']");
                    $('.modal-confirm-message-eventvalue').html(b[0].name);
                    $('.modal-confirm-message-body').html(msg);
                    $('.modal-confirm-message').modal({ show: true, backdrop: 'static', keyboard: true });
                    return false;
                },
                ExecuteCommand: function () {
                    FajesaConfig.ExecuteCommand($('.modal-confirm-message-eventvalue').html());
                    this.Close();
                },
                Close: function () {
                    $('.modal-confirm-message').modal('hide');
                }
            },
            ConfirmValue: {
                Open: function (idcontrol, idcontrolpassvalue, msg) {
                    var a = $('[id$="' + idcontrol + '"]');
                    var b = $('[id$="' + idcontrolpassvalue + '"]');
                    $('.modal-confirmvalue-message-eventvalue').html(a[0].name);
                    $('.modal-confirmvalue-message-controlpassvalue').html(idcontrolpassvalue);
                    $('.modal-confirmvalue-message-body').html(msg);
                    $('.modal-confirmvalue-message').modal({ show: true, backdrop: 'static', keyboard: true });
                    return false;
                },
                ExecuteCommand: function (value) {
                    $('[id$="' + $('.modal-confirmvalue-message-controlpassvalue').html() + '"]').val(value);
                    FajesaConfig.ExecuteCommand($('.modal-confirmvalue-message-eventvalue').html());
                    this.Close();
                },
                Close: function () {
                    $('.modal-confirmvalue-message').modal('hide');
                }
            },
            Input: {
                Open: function (idcontrolpostbak, idcontrolpassvalue, msg) {
                    var a = $('[id$="' + idcontrolpostbak + '"]');
                    var b = $('[id$="' + idcontrolpassvalue + '"]');
                    $('.modal-input-message-eventvalue').html(a[0].name);
                    $('.modal-input-message-controlpassvalue').html(idcontrolpassvalue);
                    $('.modal-input-message-body').html(msg);
                    $('.modal-input-message').modal({ show: true, backdrop: 'static', keyboard: true });
                    return false;
                },
                ExecuteCommand: function () {
                    $('[id$="' + $('.modal-input-message-controlpassvalue').html() + '"]').val($('#modal-input-message-text').val());
                    FajesaConfig.ExecuteCommand($('.modal-input-message-eventvalue').html());
                    this.Close();
                },
                Close: function () {
                    $('.modal-input-message').modal('hide');
                }
            },
            Warning: {
                Open: function (msg) {
                    $('.modal-warning-message-body').html(msg);
                    $('.modal-warning-message').modal({ show: true, backdrop: 'static', keyboard: true });
                    return false;
                },
                Close: function () {
                    $('.modal-warning-message').modal('hide');
                }
            },
        },
        CreateIFrame: function (controlId, src) {
            var iframe = '<iframe src="' + src + '" class="ifrma-tab-panel pr-3"></iframe>';
            document.getElementById(controlId).innerHTML = iframe;
        },
        InitListeners: function () {
            FajesaConfig.AplicationContentHeight();
            $(window).smartresize(function () { FajesaConfig.AplicationContentHeight(); });
            $SIDEBAR_MENU.find('a').on('click', function (ev) {
                ev.preventDefault();
                var $li = $(this).parent();
                var $item = $(this).clone();
                var title = undefined;
                var link = undefined;
                if ($item.attr('href') === undefined) {
                    $item = $(this).parent().find('a').clone();
                }
                link = $item.attr('href');
                if (link === '#' || link === '' || link === undefined) {
                    return;
                }
                if ($item.attr('aria-controls') === 'tab--Index') {
                    $li.attr("id", "sidebarmenu-tab--Index");
                    return FajesaConfig.SwitchApplicationTabMenu('tab--Index');
                }
                $item.find('i').addClass('mr-2');
                var title = $item.html();
                var uniqueName = link.replace('./', '').replace(/["&'./:=?[\]]/gi, '-').replace(/(--)/gi, '');
                var navId = "tab-" + uniqueName;
                $li.attr("id", "sidebarmenu-" + navId);
                if ($("#tabId-" + navId).length > 0) {
                    return FajesaConfig.SwitchApplicationTabMenu(navId);
                }
                if ($("#tabId-" + navId).length === 0) {
                    FajesaConfig.CreateApplicationTabMenu($li, title, link, navId);
                }
                FajesaConfig.AplicationContentHeight();
            });
            $MENU_TOGGLE.on('click', function () {
                if ($BODY.hasClass('nav-md')) {
                    $TOP_NAV.removeClass('ml-0');
                    $RIGHT_COL.removeClass('ml-0');
                    $LEFT_COL.removeClass('d-none');
                }
                else {
                    $TOP_NAV.addClass('ml-0');
                    $RIGHT_COL.addClass('ml-0');
                    $LEFT_COL.addClass('d-none');
                }
                $BODY.toggleClass('nav-md nav-sm');
                FajesaConfig.AplicationContentHeight(); //$('.dataTable').each(function () { $(this).dataTable().fnDraw(); });
            });
            $(document).on('click', '.bar_tabs .nav-link', function (e) {
                e.preventDefault();
                var tabName = $(this).attr('aria-controls');
                FajesaConfig.SwitchApplicationTabMenu(tabName);
            });
            $(document).on('click', '.application-module-menu .nav-link-menu', function (e) {
                e.preventDefault();
                var $li = $(this).parent();
                var $item = $(this).clone();
                if ($item.attr('href') === undefined) {
                    $item = $(this).parent().find('a').clone();
                }
                var title = $item.find('p').text();
                if (title === '') {
                    $item.find('i').addClass('mr-2');
                    title = $item.html();
                }
                var link = $item.attr('href');
                if (link === '#' || link === '' || link === undefined) {
                    return;
                }
                var uniqueName = link.replace('./', '').replace(/["&'./:=?[\]]/gi, '-').replace(/(--)/gi, '');
                var navId = "tab-" + uniqueName;
                if ($("#menuTabId-" + navId).length > 0) {
                    return FajesaConfig.SwitchTabMenu(navId);
                }
                if ($("#menuTabId-" + navId).length === 0) {
                    FajesaConfig.CreateTabMenu(title, link, navId);
                }
            });
            $(document).on('click', '.bar_tabs .btn-iframe-close', function (e) {
                e.preventDefault();
                var target = e.target;
                if (target.nodeName == 'I') {
                    target = e.target.offsetParent;
                }
                FajesaConfig.CloseApplicationTabMenu(target);
            });
            $(document).on('click', '.application-menu-tab .btn-iframe-close', function (e) {
                e.preventDefault();
                var target = e.target;
                if (target.nodeName == 'I') {
                    target = e.target.parentNode;
                }
                FajesaConfig.CloseTabMenu(target);
            });
            $(document).on('click', '.btn-modal-confirm-message-link', function (e) {
                e.preventDefault();
                e.stopImmediatePropagation();
                FajesaConfig.ModalMessage.Confirm.ExecuteCommand();
                return false;
            });
            $(document).on('click', '.btn-modal-confirmvalue-message-link', function (e) {
                e.preventDefault();
                e.stopImmediatePropagation();
                FajesaConfig.ModalMessage.ConfirmValue.ExecuteCommand(true);
                return false;
            });
            $(document).on('click', '.btn-modal-confirmvalue-message-cerrar-link', function (e) {
                e.preventDefault();
                e.stopImmediatePropagation();
                FajesaConfig.ModalMessage.ConfirmValue.ExecuteCommand(false);
                return false;
            });
            $(document).on('click', '.btn-modal-input-message-link', function (e) {
                e.preventDefault();
                e.stopImmediatePropagation();
                FajesaConfig.ModalMessage.Input.ExecuteCommand();
                return false;
            });
            $('[data-toggle="tooltip"]').tooltip({ container: 'body', trigger: 'hover' });
            $('.collapse-link').on('click', function () {
                var $BOX_PANEL = $(this).closest('.x_panel'), $ICON = $(this).find('i'), $BOX_CONTENT = $BOX_PANEL.find('.x_content');
                // fix for some div with hardcoded fix class
                if ($BOX_PANEL.attr('style')) {
                    $BOX_CONTENT.slideToggle(200, function () {
                        $BOX_PANEL.removeAttr('style');
                    });
                }
                else {
                    $BOX_CONTENT.slideToggle(200);
                    $BOX_PANEL.css('height', 'auto');
                }
                $ICON.toggleClass('fa-chevron-up fa-chevron-down');
            });
            $('.close-link').on('click', function () {
                var $BOX_PANEL = $(this).closest('.x_panel');
                $BOX_PANEL.remove();
            });
            $(".expand").on("click", function () {
                $(this).next().slideToggle(200);
                $expand = $(this).find(">:first-child");
                if ($expand.text() == "+") {
                    $expand.text("-");
                }
                else {
                    $expand.text("+");
                }
            });

            $("ul.dropdown-menu [data-toggle='dropdown']").on("click", function (event) {
                event.preventDefault();
                event.stopPropagation();
                //$(this).siblings().toggleClass("show");
                $(this).siblings().dropdown();
                $(this).siblings().dropdown('show');
                if (!$(this).next().hasClass('show')) {
                    $(this).parents('.dropdown-menu').first().find('.show').removeClass("show");
                }
                $(this).parents('li.nav-item.dropdown.show').on('hidden.bs.dropdown', function (e) {
                    $('.dropdown-submenu .show').removeClass("show");
                });
                $(this).siblings().dropdown('update');
            });
            $('#application-menu-tab-id, .left_col_app_id').overlayScrollbars({
                className: 'os-theme-dark',
                sizeAutoCapable: true,
                nativeScrollbarsOverlaid: {
                    showNativeScrollbars: false,
                    initialize: true
                },
                overflowBehavior: {
                    x: "hidden",
                    y: "scroll"
                },
                scrollbars: {
                    autoHide: "leave",
                    autoHideDelay: 300,
                    dragScrolling: true,
                    clickScrolling: false,
                    touchSupport: true,
                    snapHandle: false
                },
            });
            $("#preloader").animate({ opacity: "0" }, 600, function () {
                setTimeout(function () { $("#preloader").css("visibility", "hidden").fadeOut(); }, 300);
            });
            FajesaConfig.PageRequestManager.add_endRequest(function (sender, args) {
                if (args && args.get_error()) {
                    if (args.get_response()._xmlHttpRequest
                        && args.get_response()._xmlHttpRequest.responseText
                        && args.get_response()._xmlHttpRequest.responseText.indexOf('<script') === 0) {
                        window.top.document.write(args._response._xmlHttpRequest.response);
                    } else if (args && args.get_error() && args.get_error().message) {
                        $('.mensaje-error .message-body').html(args.get_error().message.substring(args.get_error().message.indexOf('Exception') + 11));
                        $('.mensaje-error').modal({ show: true, keyboard: true });
                    } else {
                        alert(args._response._xmlHttpRequest.response);
                    }
                }
            });
            //hover and retain popover when on popover content
            var originalLeave = $.fn.popover.Constructor.prototype.leave;
            $.fn.popover.Constructor.prototype.leave = function (obj) {
                var self = obj instanceof this.constructor ?
                    obj : $(obj.currentTarget)[this.type](this.getDelegateOptions()).data('bs.' + this.type);
                var container, timeout;
                originalLeave.call(this, obj);
                if (obj.currentTarget) {
                    container = $(obj.currentTarget).siblings('.popover');
                    timeout = self.timeout;
                    container.one('mouseenter', function () {
                        //We entered the actual popover – call off the dogs
                        clearTimeout(timeout);
                        //Let's monitor popover content instead
                        container.one('mouseleave', function () {
                            $.fn.popover.Constructor.prototype.leave.call(self, self);
                        });
                    });
                }
            };
            //$('body').popover({
            //    selector: '[data-popover]',
            //    trigger: 'click hover',
            //    delay: {
            //        show: 50,
            //        hide: 400
            //    }
            //});
        }
    };

    $(document).on('ready', function () {
        FajesaConfig.InitListeners();
        if (FajesaConfig.Execute) {
            $BODY.find('.left_col').removeClass('left_col_app');
            $BODY.find('.top_nav').removeClass('top_nav_app');
            $BODY.find('.right_col').removeClass('right_col_app');
            $BODY.find('.page-container').removeClass('page-container-app');
            $LEFT_COL.removeClass('d-none');
            $TAB_MODULE.removeClass('d-none');
            $TAB_MODULE_CONTENT.removeClass('d-none');
            $SIDEBAR_MENU.find('li.active').find('a').click();
        }
    });
    return FajesaConfig;
}));