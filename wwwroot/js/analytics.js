window.analyticsHelper = {
    visitorKey: "taj_portfolio_visitor_id",

    getVisitorId: function () {
        let visitorId = localStorage.getItem(this.visitorKey);

        if (!visitorId) {
            visitorId = crypto.randomUUID
                ? crypto.randomUUID()
                : "visitor_" + Date.now() + "_" + Math.random().toString(36).substring(2);

            localStorage.setItem(this.visitorKey, visitorId);
        }

        return visitorId;
    },

    setVisitorIdField: function () {
        const field = document.querySelector("input[name='visitor_id']");

        if (field) {
            field.value = this.getVisitorId();
        }
    },

    trackPageView: function (pagePath, pageTitle) {
        if (typeof gtag !== "function") {
            return;
        }

        gtag("event", "page_view", {
            visitor_id: this.getVisitorId(),
            page_path: pagePath,
            page_title: pageTitle,
            page_location: window.location.href,
            page_referrer: document.referrer || "direct",
            screen_resolution: window.screen.width + "x" + window.screen.height,
            viewport_size: window.innerWidth + "x" + window.innerHeight,
            browser_language: navigator.language || "unknown",
            timezone: Intl.DateTimeFormat().resolvedOptions().timeZone || "unknown"
        });
    },

    trackEvent: function (eventName, parameters) {
        if (typeof gtag !== "function") {
            return;
        }

        const defaultParameters = {
            visitor_id: this.getVisitorId(),
            page_location: window.location.href,
            page_path: window.location.pathname
        };

        gtag("event", eventName, {
            ...defaultParameters,
            ...(parameters || {})
        });
    }
};

document.addEventListener("DOMContentLoaded", function () {
    window.analyticsHelper.setVisitorIdField();
});
