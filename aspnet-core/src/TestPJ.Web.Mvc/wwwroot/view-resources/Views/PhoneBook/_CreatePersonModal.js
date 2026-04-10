(function ($) {
    app.modals.CreatePersonModal = function () {

        var _modalManager;
        var _personService = abp.services.app.person;

        this.init = function (modalManager) {
            _modalManager = modalManager;
        };

        this.save = function () {

            var person = {
                name: $('input[name=Name]').val(),
                surname: $('input[name=Surname]').val(),
                emailAddress: $('input[name=EmailAddress]').val()
            };

            _personService.createPerson(person).done(function () {

                abp.notify.info('Saved successfully');

                _modalManager.close();
                abp.event.trigger('app.createPersonModalSaved');

            });
        };
    };
})(jQuery);