#include <cstring>

#include "Config.h"
#include "./header/arma.hpp"

void Version(char *output, unsigned int outputSize)
{
    std::strncpy(output, PROJECT_STR, outputSize - 1);
}

//--- Finds a game exported function by its name
inline const void *FindRVFunction(const char *name)
{
#ifdef _WIN32
    return reinterpret_cast<void *>(GetProcAddress(GetModuleHandle(nullptr), name));
#else // Linux
    auto armaHandle = dlopen(nullptr, RTLD_LAZY | RTLD_NOLOAD);
    auto result = dlsym(armaHandle, name);
    dlclose(armaHandle);
    return result;
#endif
}