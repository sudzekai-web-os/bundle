global using unsafe InvocationPointer = delegate* unmanaged[Cdecl]<int>;
global using unsafe UnaryInvocationPointer = delegate* unmanaged[Cdecl]<void*, int>;
global using unsafe BinaryInvocationPointer = delegate* unmanaged[Cdecl]<void*, void*, int>;
global using unsafe AsyncBinaryInvocationPointer = delegate* unmanaged[Cdecl]<void*, void*, void>;
