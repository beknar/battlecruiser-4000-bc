// The live voice on the web: the browser's own speech (speechSynthesis), which adds nothing to
// the download. It plays by itself, outside the game's audio. The game picks a voice by name for
// each speaker (WebVoices, from the list CarrierSpeechVoices gives it: a man's for the wingman, a
// woman's for each officer) and gives each her own pitch and rate. Nothing here calls into the
// game: it asks (CarrierSpeaking), so nothing is left pointing into it when the page leaves.
mergeInto(LibraryManager.library, {
  CarrierSpeechSupported: function () {
    var s = window.speechSynthesis;
    if (!s || !window.SpeechSynthesisUtterance) return 0;
    // (Chrome lists its voices only after "voiceschanged": asking once sets it going)
    if (!window.carrierVoicesAsked) {
      window.carrierVoicesAsked = true;
      s.getVoices();
    }
    return 1;
  },

  // the browser's voices, a line each: the name, a tab, the language ("Microsoft Zira - ...\ten-US")
  CarrierSpeechVoices: function () {
    var s = window.speechSynthesis;
    var voices = s ? (s.getVoices() || []) : [];
    var lines = voices.map(function (v) { return String(v.name).replace(/[\t\n]/g, " ") + "\t" + v.lang; });
    var str = lines.join("\n");
    var size = lengthBytesUTF8(str) + 1;
    var buf = _malloc(size);
    stringToUTF8(str, buf, size);
    return buf;
  },

  // speak a line (after any being spoken) in the voice named ("": the browser's default), at a pitch and rate
  CarrierSpeak: function (text, volume, voice, pitch, rate) {
    var s = window.speechSynthesis;
    if (!s || !window.SpeechSynthesisUtterance) return 0;
    var u = new SpeechSynthesisUtterance(UTF8ToString(text));
    var name = UTF8ToString(voice);
    if (name) {
      var found = (s.getVoices() || []).filter(function (v) { return v.name === name; });
      if (found.length) u.voice = found[0];
    }
    u.lang = u.voice ? u.voice.lang : "en-US";
    u.rate = Math.max(0.5, Math.min(2, rate || 1));
    u.pitch = Math.max(0, Math.min(2, pitch || 1));
    u.volume = Math.max(0, Math.min(1, volume));
    s.speak(u);
    console.log("[Voice] speak (" + (u.voice ? u.voice.name : "the browser's voice") + ", pitch " + u.pitch + ")");
    return 1;
  },

  CarrierSpeaking: function () {
    var s = window.speechSynthesis;
    return s && (s.speaking || s.pending) ? 1 : 0;
  },

  CarrierSpeakStop: function () {
    if (window.speechSynthesis) window.speechSynthesis.cancel();
  },
});
