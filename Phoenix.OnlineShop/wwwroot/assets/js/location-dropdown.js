function bindProvinceToCity(provinceSelector, citySelector, url, defaultCityText) {
    $(document).on('change', provinceSelector, function () {
        var selectedProvinceId = $(this).val();

        if (!selectedProvinceId) {
            $(citySelector).html(`<option value="">${defaultCityText}</option>`);
            return;
        }

        $.getJSON(url, { provinceId: selectedProvinceId }, function (data) {
            var options = '';
            $.each(data, function (i, item) {
                options += `<option value='${item.id}'>${item.name}</option>`;
            });
            $(citySelector).html(options);
        });
    });
}
