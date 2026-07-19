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

    getDeviceType: function () {
        const width = window.innerWidth;

        if (width <= 767) {
            return "mobile";
        }

        if (width <= 1024) {
            return "tablet";
        }

        return "desktop";
    },

    setVisitorIdField: function () {
        const field = document.querySelector("input[name='visitor_id']");

        if (field) {
            field.value = this.getVisitorId();
        }
    },

    trackPageView: function (pagePath, pageTitle) {
        const pageViewData = {
            visitor_id: this.getVisitorId(),
            page_path: pagePath,
            page_title: pageTitle,
            page_location: window.location.href,
            page_referrer: document.referrer || "direct",
            screen_resolution: window.screen.width + "x" + window.screen.height,
            viewport_size: window.innerWidth + "x" + window.innerHeight,
            browser_language: navigator.language || "unknown",
            timezone: Intl.DateTimeFormat().resolvedOptions().timeZone || "unknown"
        };

        if (typeof gtag === "function") {
            gtag("event", "page_view", pageViewData);
        }

        const emailEventName = pagePath === "/" ? "profile_visit" : "page_navigation";

        this.sendClickEmailAlert(emailEventName, pageViewData);
    },

    sendClickEmailAlert: function (eventName, parameters) {
        const allowedEvents = [
            "profile_visit",
            "page_navigation",
            "image_preview_open",
            "resume_download",
            "whatsapp_click",
            "email_click",
            "email_instead_click",
            "social_link_click",
            "linkedin_click",
            "github_click",
            "lead_form_submit"
        ];

        if (!allowedEvents.includes(eventName)) {
            return;
        }

        const alertData = {
            _subject: "Portfolio Alert - " + eventName,
            _template: "table",
            _captcha: "false",

            event_name: eventName,
            visitor_id: this.getVisitorId(),

            clicked_item:
                parameters?.image_name ||
                parameters?.file_name ||
                parameters?.platform ||
                parameters?.page_title ||
                parameters?.page_path ||
                parameters?.source ||
                "Unknown",

            clicked_type:
                parameters?.image_type ||
                parameters?.type ||
                eventName,

            page_url: window.location.href,
            page_path: window.location.pathname,
            page_title: document.title,
            referrer: document.referrer || "direct",

            device_type: this.getDeviceType(),
            browser_language: navigator.language || "unknown",
            timezone: Intl.DateTimeFormat().resolvedOptions().timeZone || "unknown",
            screen_resolution: window.screen.width + "x" + window.screen.height,
            viewport_size: window.innerWidth + "x" + window.innerHeight,
            clicked_at: new Date().toLocaleString()
        };

        fetch("https://formsubmit.co/ajax/mktajmuhammad@gmail.com", {
            method: "POST",
            headers: {
                "Content-Type": "application/json",
                "Accept": "application/json"
            },
            body: JSON.stringify(alertData)
        })
            .then(function (response) {
                if (!response.ok) {
                    console.warn("Click alert email failed.", response.status);
                    return;
                }

                console.log("Portfolio email alert sent:", eventName);
            })
            .catch(function (error) {
                console.warn("Click alert email error:", error);
            });
    },

    trackEvent: function (eventName, parameters) {
        const defaultParameters = {
            visitor_id: this.getVisitorId(),
            page_location: window.location.href,
            page_path: window.location.pathname
        };

        const finalParameters = {
            ...defaultParameters,
            ...(parameters || {})
        };

        if (typeof gtag === "function") {
            gtag("event", eventName, finalParameters);
        }

        this.sendClickEmailAlert(eventName, finalParameters);
    }
};

document.addEventListener("DOMContentLoaded", function () {
    window.analyticsHelper.setVisitorIdField();
});
