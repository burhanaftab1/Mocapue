#include "Modules/ModuleManager.h"
#include "OpenMoCapUE/OpenMoCapUE.h"

class FOpenMoCapUEModule : public IModuleInterface
{
public:
    virtual void StartupModule() override {}
    virtual void ShutdownModule() override {}
};

IMPLEMENT_MODULE(FOpenMoCapUEModule, OpenMoCapUE);
