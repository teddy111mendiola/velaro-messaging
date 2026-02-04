interface Config {
  rootUrl: string;
  contactIdAccessor: () => number | undefined;
  siteIdAccessor: () => string | undefined;
  deploymentIdAccessor: () => string | undefined;
  hrefAccessor: () => string | undefined;
}

export default class RestService {
  rootUrl = "";
  contactIdAccessor: () => number | undefined;
  siteIdAccessor: () => string | undefined;
  deploymentIdAccessor: () => string | undefined;
  hrefAccessor: () => string | undefined;

  get contactId() {
    return this.contactIdAccessor();
  }

  get siteId() {
    return this.siteIdAccessor();
  }

  get deploymentId() {
    return this.deploymentIdAccessor();
  }

  get href() {
    return this.hrefAccessor();
  }

  constructor(config: Config) {
    this.rootUrl = config.rootUrl;
    this.contactIdAccessor = config.contactIdAccessor;
    this.siteIdAccessor = config.siteIdAccessor;
    this.deploymentIdAccessor = config.deploymentIdAccessor;
    this.hrefAccessor = config.hrefAccessor;
  }

  get(endpoint: string) {
    return fetch(`${this.rootUrl}/${endpoint}`, {
      method: "get",
      headers: {
        "content-type": "application/json",
        ...this.getAuthHeaders()
      }
    });
  }

  post(endpoint: string, data?: any) {
    return fetch(`${this.rootUrl}/${endpoint}`, {
      method: "post",
      body: data ? JSON.stringify(data) : undefined,
      headers: {
        "content-type": "application/json",
        ...this.getAuthHeaders()
      }
    });
  }

  put(endpoint: string, data?: any) {
    return fetch(`${this.rootUrl}/${endpoint}`, {
      method: "put",
      body: data ? JSON.stringify(data) : undefined,
      headers: {
        "content-type": "application/json",
        ...this.getAuthHeaders()
      }
    });
  }

  delete(endpoint: string, data?: any) {
    return fetch(`${this.rootUrl}/${endpoint}`, {
      method: "delete",
      body: data ? JSON.stringify(data) : undefined,
      headers: {
        "content-type": "application/json",
        ...this.getAuthHeaders()
      }
    });
  }

  postFormData(endpoint: string, formData: FormData) {
    return fetch(`${this.rootUrl}/${endpoint}`, {
      method: "post",
      body: formData,
      headers: this.getAuthHeaders()
    });
  }

  private getAuthHeaders() {
    const headers: any = {};

    if (this.siteId) {
      headers["vmsg-siteId"] = this.siteId;
    }

    if (this.contactId) {
      headers["vmsg-contact"] = this.contactId;
    }

    if (this.deploymentId) {
      headers["vmsg-deploymentId"] = this.deploymentId;
    }

    if (this.href) {
      headers["vmsg-href"] = this.href;
    }

    return headers;
  }
}
