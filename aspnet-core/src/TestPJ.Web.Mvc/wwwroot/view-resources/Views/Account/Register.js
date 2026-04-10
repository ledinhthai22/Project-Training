(function () {
  var _$form = $("#RegisterForm");

  $.validator.addMethod(
    "customUsername",
    function (value, element) {
      if (value === _$form.find('input[name="EmailAddress"]').val()) {
        return true;
      }

      return !$.validator.methods.email.apply(this, arguments);
    },
    abp.localization.localize(
      "RegisterFormUserNameInvalidMessage",
      "TestPJ",
    ),
  );

  _$form.validate({
    rules: {
      UserName: {
        required: true,
        customUsername: true,
      },
    },
  });
})();
