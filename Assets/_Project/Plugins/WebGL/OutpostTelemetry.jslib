mergeInto(LibraryManager.library, {
  OutpostReport: function(json) {
    window.outpostSnapshot = JSON.parse(UTF8ToString(json));
  }
});
