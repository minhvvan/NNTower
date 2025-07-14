var NativeBridgePlugin = {
    CallJS: function(jsCodePtr) {
        var jsCode = UTF8ToString(jsCodePtr);
        try {
            eval(jsCode);
        } catch (error) {
            console.error('JavaScript 실행 오류:', error);
        }
    }
};

mergeInto(LibraryManager.library, NativeBridgePlugin);