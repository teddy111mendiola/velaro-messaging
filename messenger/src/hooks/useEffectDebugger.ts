import react from "react";
import usePrevious from "./usePrevious";

export default function useEffectDebugger(
  effectHook: () => void,
  dependencies: any[],
  dependencyNames: string[] = []
) {
  const previousDeps = usePrevious(dependencies, []);

  const changedDeps = dependencies.reduce((accum, dependency, index) => {
    if (dependency !== previousDeps[index]) {
      const keyName = dependencyNames[index] || index;
      return {
        ...accum,
        [keyName]: {
          before: previousDeps[index],
          after: dependency
        }
      };
    }

    return accum;
  }, {});

  if (Object.keys(changedDeps).length) {
    console.log("[use-effect-debugger] ", changedDeps);
  }

  react.useEffect(effectHook, dependencies);
}
