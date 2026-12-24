// The browser side of LocalStorage.cs. Unity links .jslib files into WebGL builds only.
// localStorage can throw on any access: blocked (private mode, iframe) or full. Those values stay in `unsaved` until
// the page closes. It lives here and not in C#, because every scene load creates a new save store.
// The __deps lists name what each function uses. Without them the linker may leave those helpers out of the build.
var VoltwreckStorageLibrary = {
  $VoltwreckStorage: {
    unsaved: {}, // key -> text, or null for a key that could not be removed
    hasWarned: false,

    warnOnce: function (error) {
      if (!VoltwreckStorage.hasWarned) {
        VoltwreckStorage.hasWarned = true;
        console.warn("Voltwreck: localStorage is not available, progress is kept until the page closes. " + error);
      }
    },

    read: function (key) {
      if (key in VoltwreckStorage.unsaved) {
        return VoltwreckStorage.unsaved[key];
      }
      try {
        return window.localStorage.getItem(key);
      } catch (error) {
        VoltwreckStorage.warnOnce(error);
        return null;
      }
    },

    write: function (key, value) {
      try {
        window.localStorage.setItem(key, value);
        delete VoltwreckStorage.unsaved[key];
      } catch (error) {
        VoltwreckStorage.unsaved[key] = value;
        VoltwreckStorage.warnOnce(error);
      }
    },

    remove: function (key) {
      try {
        window.localStorage.removeItem(key);
        delete VoltwreckStorage.unsaved[key];
      } catch (error) {
        VoltwreckStorage.unsaved[key] = null;
        VoltwreckStorage.warnOnce(error);
      }
    }
  },

  VoltwreckStorageRead__deps: ["$VoltwreckStorage", "$UTF8ToString", "$lengthBytesUTF8", "$stringToUTF8", "malloc"],
  VoltwreckStorageRead: function (keyPointer) {
    var value = VoltwreckStorage.read(UTF8ToString(keyPointer));
    if (value === null) {
      return 0; // null in C#
    }
    // Unity frees this memory after copying the text into a C# string.
    var size = lengthBytesUTF8(value) + 1;
    var buffer = _malloc(size);
    stringToUTF8(value, buffer, size);
    return buffer;
  },

  VoltwreckStorageWrite__deps: ["$VoltwreckStorage", "$UTF8ToString"],
  VoltwreckStorageWrite: function (keyPointer, valuePointer) {
    VoltwreckStorage.write(UTF8ToString(keyPointer), UTF8ToString(valuePointer));
  },

  VoltwreckStorageRemove__deps: ["$VoltwreckStorage", "$UTF8ToString"],
  VoltwreckStorageRemove: function (keyPointer) {
    VoltwreckStorage.remove(UTF8ToString(keyPointer));
  }
};

mergeInto(LibraryManager.library, VoltwreckStorageLibrary);
