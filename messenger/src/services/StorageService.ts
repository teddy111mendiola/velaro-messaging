const context = "vmsg";

export default class StorageService {
  get(key: string): any {
    const item = window.localStorage.getItem(`${context}_${key}`);
    if (!item) {
      return undefined;
    }

    try {
      return JSON.parse(item);
    } catch (err) {
      console.error(err);
      return undefined;
    }
  }

  set(key: string, value: any) {
    window.localStorage.setItem(`${context}_${key}`, JSON.stringify(value));
  }

  remove(key: string) {
    window.localStorage.removeItem(`${context}_${key}`);
  }
}
