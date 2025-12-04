$('#btnHesap').click(function () {

    var a = $("#a").val();
    var devam = parseInt(a);
    devam = (devam * 4) / 100;

    var b = $("#b").val();
    var caba = parseInt(b);
    caba = (caba * 4) / 100;

    var c = $("#c").val();
    var isYapma = parseInt(c);
    isYapma = (isYapma * 4) / 100;

    var d = $("#d").val();
    var davranis = parseInt(d);
    davranis = (davranis * 4) / 100;

    var e = $("#e").val();
    var isArkadaslari = parseInt(e);
    isArkadaslari = (isArkadaslari * 4) / 100;

    var f = $("#f").val();
    var proje = parseInt(f);
    proje = (proje * 15) / 100;

    var g = $("#g").val();
    var duzen = parseInt(g);
    duzen = (duzen * 5) / 100;

    var h = $("#h").val();
    var sunum = parseInt(h);
    sunum = (sunum * 5) / 100;

    var i = $("#i").val();
    var icerik = parseInt(i);
    icerik = (icerik * 15) / 100;

    var j = $("#j").val();
    var mulakat = parseInt(j);
    mulakat = (mulakat * 40) / 100;

    var k = $("#k").val();
    var stajGunu = parseInt(k);

    var sonuc = devam + caba + isYapma + davranis + isArkadaslari + proje + duzen + sunum + icerik + mulakat;
    var kabul = (stajGunu * sonuc) / 100;
    $('#txtKabul').val(kabul);
});