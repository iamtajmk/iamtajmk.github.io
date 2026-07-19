window.contactFormHelper = {
    submit: function (event) {
        event.preventDefault();

        const form = event.target;
        const status = document.getElementById("contactFormStatus");
        const button = form.querySelector("button[type='submit']");

        if (status) {
            status.textContent = "Sending your message...";
            status.className = "contact-form-status sending";
        }

        if (button) {
            button.disabled = true;
            button.textContent = "Sending...";
        }

        const formData = new FormData(form);
        formData.append("submitted_local_time", new Date().toLocaleString());
formData.append("submitted_timezone", Intl.DateTimeFormat().resolvedOptions().timeZone);
formData.append("submitted_utc_time", new Date().toISOString());

        fetch(form.action, {
            method: "POST",
            body: formData,
            headers: {
                "Accept": "application/json"
            }
        })
            .then(function (response) {
                if (!response.ok) {
                    throw new Error("Form submission failed.");
                }

                if (status) {
                    status.textContent = "Message sent successfully. I will get back to you soon.";
                    status.className = "contact-form-status success";
                }

                form.reset();

                if (window.analyticsHelper) {
                    window.analyticsHelper.trackEvent("lead_form_submit", {
                        source: "contact_form"
                    });
                }
            })
            .catch(function () {
                if (status) {
                    status.textContent = "Something went wrong. Please try again or use email instead.";
                    status.className = "contact-form-status error";
                }
            })
            .finally(function () {
                if (button) {
                    button.disabled = false;
                    button.textContent = "Send Message";
                }
            });

        return false;
    }
};
